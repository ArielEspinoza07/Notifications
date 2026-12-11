namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class PhoneNumberTests
{
    [Theory]
    [InlineData("+14155550100")]
    [InlineData("+34612345678")]
    [InlineData("+12345678")]
    [InlineData("+123456789012345")]
    public void Constructor_WithE164Number_ShouldKeepValue(string value)
    {
        var phone = new PhoneNumber(value);

        Assert.Equal(value, phone.Value);
        Assert.Equal(value, phone.ToString());
    }

    [Theory]
    [InlineData("14155550100")]
    [InlineData("+1 415 555 0100")]
    [InlineData("+1-415-555-0100")]
    [InlineData("+1(415)5550100")]
    [InlineData("+04155550100")]
    [InlineData("+1234567")]
    [InlineData("+1234567890123456")]
    [InlineData("+")]
    [InlineData(" +14155550100")]
    [InlineData("+1415555010a")]
    [InlineData("+١٤١٥٥٥٥٠١٠٠")]
    public void Constructor_WithInvalidNumber_ShouldThrow(string value)
    {
        var exception = Assert.Throws<ArgumentException>(() => new PhoneNumber(value));

        Assert.Equal("value", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyValue_ShouldThrow(string value)
    {
        Assert.Throws<ArgumentException>(() => new PhoneNumber(value));
    }

    [Fact]
    public void Constructor_WithNull_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() => new PhoneNumber(null!));
    }

    [Fact]
    public void ValueEquality_WithSameValue_ShouldBeEqual()
    {
        Assert.Equal(new PhoneNumber("+14155550100"), new PhoneNumber("+14155550100"));
    }
}