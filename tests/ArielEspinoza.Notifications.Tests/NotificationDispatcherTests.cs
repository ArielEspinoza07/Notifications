using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Testing;

using NSubstitute;

namespace ArielEspinoza.Notifications.Tests;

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

        var dispatcher = CreateDispatcher([channel1, channel2]);
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));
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

        var dispatcher = CreateDispatcher([failingChannel, healthyChannel]);
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));
        var notification = new MultiChannelNotification();

        var result = await dispatcher.SendAsync(recipient, notification);

        Assert.True(result.IsFailure);
        Assert.Equal(expectedError, result.Error);
        await healthyChannel.Received(1).SendAsync(recipient, notification, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenMultipleChannelsFailValidation_ShouldReturnValidationErrorWithAllErrors()
    {
        var dispatcher = CreateDispatcher(
        [
            FailingChannel(Error.Validation("Channel1.Invalid", "Error 1")),
            FailingChannel(Error.Validation("Channel2.Invalid", "Error 2")),
        ]);

        var result = await dispatcher.SendAsync(new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), new MultiChannelNotification());

        var validationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(["Channel1.Invalid", "Channel2.Invalid"], validationError.Errors.Select(e => e.Code));
    }

    [Fact]
    public async Task SendAsync_WhenAnyFailureIsNotValidation_ShouldReturnFirstNonValidationError()
    {
        var smtpDown = Error.Failure("Mail.Down", "SMTP down");
        var dispatcher = CreateDispatcher(
        [
            FailingChannel(Error.Validation("Channel1.Invalid", "Error 1")),
            FailingChannel(smtpDown),
            FailingChannel(Error.Failure("Push.Down", "Push down")),
        ]);

        var result = await dispatcher.SendAsync(new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), new MultiChannelNotification());

        Assert.Equal(smtpDown, result.Error);
        Assert.Equal(ErrorType.Failure, result.Error.Type);
    }

    [Fact]
    public async Task SendAsync_ToSeveralRecipients_ShouldAggregateTheirErrors()
    {
        var dispatcher = CreateDispatcher([FailingChannel(Error.Validation("Mail.Invalid", "Invalid"))]);

        var result = await dispatcher.SendAsync(
            [new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()))],
            new MultiChannelNotification());

        var validationError = Assert.IsType<ValidationError>(result.Error);
        Assert.Equal(2, validationError.Errors.Count);
    }

    [Fact]
    public async Task SendAsync_ToSeveralRecipients_ShouldNotRunRecipientsConcurrently()
    {
        // Channels such as the EF Core one share a scoped DbContext, which does not support concurrent use.
        var channel = new ConcurrencyTrackingChannel();
        var dispatcher = CreateDispatcher([channel]);
        var recipients = Enumerable.Range(0, 5).Select(_ => new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()))).ToList();

        var result = await dispatcher.SendAsync(recipients, new MultiChannelNotification());

        Assert.True(result.IsSuccess);
        Assert.Equal(5, channel.Calls);
        Assert.Equal(1, channel.MaxConcurrency);
    }

    [Fact]
    public async Task SendAsync_WhenCancelled_ShouldThrowInsteadOfReturningFailure()
    {
        var channel = Substitute.For<INotificationChannel>();
        channel.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns<Task<Result>>(call =>
            {
                call.Arg<CancellationToken>().ThrowIfCancellationRequested();
                return Task.FromResult(Result.Success());
            });
        var dispatcher = CreateDispatcher([channel]);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            dispatcher.SendAsync(new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), new MultiChannelNotification(), cts.Token));
    }

    [Fact]
    public async Task SendAsync_WhenChannelThrows_ShouldReturnUnhandledExceptionFailure()
    {
        var channel = Substitute.For<INotificationChannel>();
        channel.Name.Returns("Mail");
        channel.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns<Task<Result>>(_ => throw new InvalidOperationException("Connection string: Password=secret"));
        var logger = new FakeLogger<NotificationDispatcher>();
        var dispatcher = new NotificationDispatcher([channel], logger);

        var result = await dispatcher.SendAsync(new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), new MultiChannelNotification());

        Assert.Equal("Notifications.Mail.UnhandledException", result.Error.Code);
        Assert.Equal(ErrorType.Failure, result.Error.Type);
        Assert.DoesNotContain("secret", result.Error.Message, StringComparison.Ordinal);
        var log = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, log.Level);
        Assert.IsType<InvalidOperationException>(log.Exception);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendAsync_WhenRecipientHasNoId_ShouldThrow(string id)
    {
        var dispatcher = CreateDispatcher([Substitute.For<INotificationChannel>()]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            dispatcher.SendAsync(new BasicNotifiable(new RawIdentifier(id)), new MultiChannelNotification()));
    }

    [Fact]
    public async Task SendAsync_WhenRecipientIdIsNull_ShouldThrow()
    {
        var dispatcher = CreateDispatcher([Substitute.For<INotificationChannel>()]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            dispatcher.SendAsync(new BasicNotifiable(null!), new MultiChannelNotification()));
    }

    // A custom identifier, which unlike StringNotifiableIdentifier does not validate its value.
    private sealed record RawIdentifier(string Value) : INotifiableIdentifier;

    private static NotificationDispatcher CreateDispatcher(IEnumerable<INotificationChannel> channels) =>
        new(channels, NullLogger<NotificationDispatcher>.Instance);

    private static INotificationChannel FailingChannel(Error error)
    {
        var channel = Substitute.For<INotificationChannel>();
        channel.SendAsync(Arg.Any<INotifiable>(), Arg.Any<INotification>(), Arg.Any<CancellationToken>())
            .Returns(error);
        return channel;
    }

    private sealed class ConcurrencyTrackingChannel : INotificationChannel
    {
        private int _active;

        public string Name => "Tracking";
        public int Calls { get; private set; }
        public int MaxConcurrency { get; private set; }

        public async Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default)
        {
            var active = Interlocked.Increment(ref _active);
            MaxConcurrency = Math.Max(MaxConcurrency, active);
            Calls++;
            await Task.Delay(10, ct);
            Interlocked.Decrement(ref _active);
            return Result.Success();
        }
    }
}