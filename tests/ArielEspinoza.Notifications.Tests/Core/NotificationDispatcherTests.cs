using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using NSubstitute;

namespace ArielEspinoza.Notifications.Tests.Core;

public sealed class NotificationDispatcherTests
{
    [Fact]
    public async Task SendAsync_WhenAllChannelsSucceed_ShouldReturnSuccess()
    {
        var channel1 = Substitute.For<INotificationChannel>();
        var channel2 = Substitute.For<INotificationChannel>();
        channel1.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        channel2.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var dispatcher = new NotificationDispatcher([channel1, channel2]);
        var recipient = new BasicNotifiable(Guid.NewGuid());
        var notification = new MultiChannelNotification();

        var result = await dispatcher.SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await channel1.Received(1).SendAsync(recipient, notification, Arg.Any<CancellationToken>());
        await channel2.Received(1).SendAsync(recipient, notification, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenOneChannelFails_ShouldReturnSingleErrorAndStillExecuteOthers()
    {
        var expectedError = Error.Failure("Mail.Failed", "SMTP down");
        var failingChannel = Substitute.For<INotificationChannel>();
        var healthyChannel = Substitute.For<INotificationChannel>();

        failingChannel.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(expectedError);
        healthyChannel.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var dispatcher = new NotificationDispatcher([failingChannel, healthyChannel]);
        var recipient = new BasicNotifiable(Guid.NewGuid());
        var notification = new MultiChannelNotification();

        var result = await dispatcher.SendAsync(recipient, notification);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error);
        await healthyChannel.Received(1).SendAsync(recipient, notification, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenMultipleChannelsFail_ShouldReturnValidationErrorWithAllErrors()
    {
        var channel1 = Substitute.For<INotificationChannel>();
        var channel2 = Substitute.For<INotificationChannel>();

        channel1.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(Error.Failure("Channel1.Error", "Error 1"));
        channel2.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(Error.Failure("Channel2.Error", "Error 2"));

        var dispatcher = new NotificationDispatcher([channel1, channel2]);
        var result = await dispatcher.SendAsync(new BasicNotifiable(Guid.NewGuid()), new MultiChannelNotification());

        Assert.True(result.IsFailure);
        var validationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(2, validationError.Errors.Count);
    }
}