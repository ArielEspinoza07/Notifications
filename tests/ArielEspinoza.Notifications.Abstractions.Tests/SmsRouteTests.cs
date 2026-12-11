namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class SmsRouteTests
{
    [Fact]
    public void SmsRoute_ShouldBeAnOnDemandSmsRecipientIdentifiedByItsNumber()
    {
        var route = new SmsRoute(new PhoneNumber("+14155550100"));

        Assert.IsAssignableFrom<IOnDemandNotifiable>(route);
        Assert.Equal("+14155550100", route.Phone.Value);
        Assert.Equal("sms:+14155550100", route.Id.Value);
    }

    [Fact]
    public void SmsRoute_WhenPhoneIsNull_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() => new SmsRoute(null!));
    }
}