using ArielEspinoza.Notifications.Abstractions;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class SlackMessageTests
{
    [Fact]
    public void SlackMessage_ShouldKeepTextAndChannel()
    {
        var message = new SlackMessage("Hi") { Channel = "#alerts" };

        Assert.Equal("Hi", message.Text);
        Assert.Equal("#alerts", message.Channel);
        Assert.Null(new SlackMessage("Hi").Channel);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SlackMessage_WhenTextIsMissing_ShouldThrow(string? text)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => new SlackMessage(text!));

        Assert.Equal(nameof(SlackMessage.Text), exception.ParamName);
    }

    [Fact]
    public void SlackMessage_WhenWithSetsAnEmptyText_ShouldThrow()
    {
        var message = new SlackMessage("Hi");

        Assert.Throws<ArgumentException>(() => message with { Text = " " });
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SlackMessage_WhenChannelIsEmpty_ShouldThrow(string channel)
    {
        var exception = Assert.Throws<ArgumentException>(() => new SlackMessage("Hi") { Channel = channel });

        Assert.Equal(nameof(SlackMessage.Channel), exception.ParamName);
    }
}