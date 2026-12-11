using ArielEspinoza.Notifications.Abstractions;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class SlackRouteTests
{
    [Fact]
    public void SlackRoute_ShouldBeAnOnDemandSlackRecipientIdentifiedByItsChannel()
    {
        var route = new SlackRoute("#alerts");

        Assert.IsAssignableFrom<IOnDemandNotifiable>(route);
        Assert.Equal("#alerts", route.SlackChannel);
        Assert.Equal("slack:#alerts", route.Id.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SlackRoute_WhenChannelIsMissing_ShouldThrow(string? channel)
    {
        Assert.ThrowsAny<ArgumentException>(() => new SlackRoute(channel!));
    }
}