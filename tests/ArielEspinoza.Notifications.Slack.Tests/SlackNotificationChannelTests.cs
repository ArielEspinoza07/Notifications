using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NSubstitute;

namespace ArielEspinoza.Notifications.Slack.Tests;

public sealed class SlackNotificationChannelTests
{
    private readonly ISlackSender _sender = Substitute.For<ISlackSender>();

    public SlackNotificationChannelTests()
    {
        _sender.SendAsync(Arg.Any<string>(), Arg.Any<SlackMessage>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
    }

    [Fact]
    public async Task SendAsync_ShouldPostToTheRecipientChannel()
    {
        var recipient = new SlackUser(new StringNotifiableIdentifier("ana"), "U0123456789");

        var result = await Send(recipient, new SlackNotification(new SlackMessage("Hi")));

        Assert.True(result.IsSuccess);
        await _sender.Received(1).SendAsync("U0123456789", Arg.Is<SlackMessage>(m => m.Text == "Hi"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithSlackRoute_ShouldPostToTheRouteChannel()
    {
        var result = await Send(new SlackRoute("#alerts"), new SlackNotification(new SlackMessage("Hi")));

        Assert.True(result.IsSuccess);
        await _sender.Received(1).SendAsync("#alerts", Arg.Any<SlackMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenTheMessageSetsAChannel_ShouldPostThere()
    {
        var notification = new SlackNotification(new SlackMessage("Hi") { Channel = "#sales" });

        await Send(new SlackRoute("#alerts"), notification);

        await _sender.Received(1).SendAsync("#sales", Arg.Any<SlackMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenTextIsEmpty_ShouldReturnValidationErrorWithoutPosting()
    {
        var result = await Send(new SlackRoute("#alerts"), new SlackNotification(new SlackMessage(" ")));

        Assert.Equal("Notifications.Slack.EmptyText", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task SendAsync_WhenThereIsNoChannel_ShouldReturnValidationErrorWithoutPosting()
    {
        var recipient = new SlackUser(new StringNotifiableIdentifier("ana"), "");

        var result = await Send(recipient, new SlackNotification(new SlackMessage("Hi")));

        Assert.Equal("Notifications.Slack.EmptyChannel", result.Error.Code);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task SendAsync_WhenToSlackFails_ShouldReturnItsError()
    {
        var error = Error.Validation("Order.Missing", "The order is missing.");

        var result = await Send(new SlackRoute("#alerts"), new SlackNotification(error));

        Assert.Equal("Order.Missing", result.Error.Code);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task SendAsync_WhenRecipientIsNotSlackNotifiable_ShouldSkip()
    {
        var recipient = new BasicNotifiable(new StringNotifiableIdentifier("ana"));

        var result = await Send(recipient, new SlackNotification(new SlackMessage("Hi")));

        Assert.True(result.IsSuccess);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task AddSlack_ShouldRegisterTheChannelOnce()
    {
        var services = new ServiceCollection();
        services.AddNotifications()
            .AddSlack(o => o.BotToken = "xoxb-test")
            .AddSlack(o => o.BotToken = "xoxb-test");
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var channels = scope.ServiceProvider.GetServices<INotificationChannel>();

        Assert.IsType<SlackNotificationChannel>(Assert.Single(channels));
    }

    [Fact]
    public async Task AddSlack_WhenBotTokenIsMissing_ShouldFailOnStart()
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddSlack(o => o.BotToken = " ");
        await using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IStartupValidator>().Validate());
        Assert.Contains("BotToken", exception.Message, StringComparison.Ordinal);
    }

    private Task<Result> Send(INotifiable recipient, INotification notification) =>
        ((INotificationChannel)new SlackNotificationChannel(_sender)).SendAsync(recipient, notification);

    private sealed record SlackUser(INotifiableIdentifier Id, string SlackChannel) : ISlackNotifiable;

    private sealed class SlackNotification(Result<SlackMessage> message) : ISlackNotification
    {
        public Result<SlackMessage> ToSlack(ISlackNotifiable recipient) => message;
    }
}