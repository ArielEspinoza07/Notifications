using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace ArielEspinoza.Notifications.Tests;

public sealed class SmsNotificationChannelTests
{
    private readonly ISmsSender _sender = Substitute.For<ISmsSender>();

    public SmsNotificationChannelTests()
    {
        _sender.SendAsync(default!, default!, default).ReturnsForAnyArgs(Result.Success());
    }

    [Fact]
    public async Task SendAsync_ShouldSendTheMessageToTheRecipientPhone()
    {
        var phone = new PhoneNumber("+14155550100");
        var recipient = new SmsCustomer(new StringNotifiableIdentifier("ana"), phone);

        var result = await Send(recipient, new SmsNotification(new SmsMessage("Your code is 123456")));

        Assert.True(result.IsSuccess);
        await _sender.Received(1).SendAsync(
            phone,
            Arg.Is<SmsMessage>(m => m.Text == "Your code is 123456"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithSmsRoute_ShouldSendToTheRouteNumber()
    {
        var phone = new PhoneNumber("+34612345678");

        var result = await Send(new SmsRoute(phone), new SmsNotification(new SmsMessage("Hi")));

        Assert.True(result.IsSuccess);
        await _sender.Received(1).SendAsync(phone, Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenRecipientHasNoPhone_ShouldReturnValidationErrorWithoutSending()
    {
        var recipient = new SmsCustomer(new StringNotifiableIdentifier("ana"), null!);

        var result = await Send(recipient, new SmsNotification(new SmsMessage("Hi")));

        Assert.Equal("Notifications.Sms.MissingPhone", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task SendAsync_WhenToSmsFails_ShouldReturnItsErrorWithoutSending()
    {
        var error = Error.Validation("Order.Missing", "The order is missing.");

        var result = await Send(new SmsRoute(new PhoneNumber("+14155550100")), new SmsNotification(error));

        Assert.Equal("Order.Missing", result.Error.Code);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task SendAsync_WhenSenderFails_ShouldReturnItsError()
    {
        _sender.SendAsync(default!, default!, default)
            .ReturnsForAnyArgs(Error.Failure("Twilio.Rejected", "Rejected."));

        var result = await Send(new SmsRoute(new PhoneNumber("+14155550100")), new SmsNotification(new SmsMessage("Hi")));

        Assert.Equal("Twilio.Rejected", result.Error.Code);
    }

    [Fact]
    public async Task SendAsync_WhenRecipientIsNotSmsNotifiable_ShouldSkip()
    {
        var recipient = new BasicNotifiable(new StringNotifiableIdentifier("ana"));

        var result = await Send(recipient, new SmsNotification(new SmsMessage("Hi")));

        Assert.True(result.IsSuccess);
        await _sender.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public void AddSms_CalledTwice_ShouldRegisterTheChannelAndSenderOnce()
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddSms<FakeSmsSender>().AddSms<FakeSmsSender>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.Single(scope.ServiceProvider.GetServices<INotificationChannel>().OfType<SmsNotificationChannel>());
        Assert.Single(scope.ServiceProvider.GetServices<ISmsSender>());
        Assert.IsType<FakeSmsSender>(scope.ServiceProvider.GetRequiredService<ISmsSender>());
    }

    [Fact]
    public void AddSms_WhenASenderIsAlreadyRegistered_ShouldKeepIt()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_sender);
        services.AddNotifications().AddSms<FakeSmsSender>();

        using var provider = services.BuildServiceProvider();

        Assert.Same(_sender, provider.GetRequiredService<ISmsSender>());
    }

    private Task<Result> Send(INotifiable recipient, INotification notification)
        => ((INotificationChannel)new SmsNotificationChannel(_sender)).SendAsync(recipient, notification);

    private sealed record SmsCustomer(INotifiableIdentifier Id, IPhoneNumber Phone) : ISmsNotifiable;

    private sealed class SmsNotification(Result<SmsMessage> message) : ISmsNotification
    {
        public Result<SmsMessage> ToSms(ISmsNotifiable recipient) => message;
    }

    private sealed class FakeSmsSender : ISmsSender
    {
        public Task<Result> SendAsync(IPhoneNumber phone, SmsMessage message, CancellationToken ct = default)
            => Task.FromResult(Result.Success());
    }
}