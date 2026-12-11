using ArielEspinoza.Notifications.Abstractions;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class MailRouteTests
{
    [Fact]
    public void MailRoute_ShouldBeAnOnDemandMailRecipientIdentifiedByItsAddress()
    {
        var route = new MailRoute(new EmailAddress("sales@example.com"));

        Assert.IsAssignableFrom<IOnDemandNotifiable>(route);
        Assert.Equal("sales@example.com", route.Email.Value);
        Assert.Equal("mail:sales@example.com", route.Id.Value);
        Assert.Equal("mail:sales@example.com", ((INotifiable)route).Id.Value);
    }

    [Fact]
    public void MailRoute_WhenEmailIsNull_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() => new MailRoute(null!));
    }
}