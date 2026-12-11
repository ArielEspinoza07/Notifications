namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class SmsMessageTests
{
    [Fact]
    public void SmsMessage_ShouldKeepText()
    {
        Assert.Equal("Your code is 123456", new SmsMessage("Your code is 123456").Text);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SmsMessage_WhenTextIsMissing_ShouldThrow(string? text)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => new SmsMessage(text!));

        Assert.Equal(nameof(SmsMessage.Text), exception.ParamName);
    }

    [Fact]
    public void SmsMessage_WhenWithSetsAnEmptyText_ShouldThrow()
    {
        var message = new SmsMessage("Hi");

        Assert.Throws<ArgumentException>(() => message with { Text = " " });
    }
}