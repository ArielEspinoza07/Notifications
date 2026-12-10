namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class EmailAddressTests
{
    [Fact]
    public void Constructor_WithValidAddress_ShouldKeepValue()
    {
        var email = new EmailAddress("ariel@example.com");

        Assert.Equal("ariel@example.com", email.Value);
        Assert.Equal("ariel@example.com", email.ToString());
    }

    [Theory]
    [InlineData("not an email")]
    [InlineData("missing-at.example.com")]
    [InlineData("Ariel <ariel@example.com>")]
    [InlineData(" ariel@example.com")]
    public void Constructor_WithInvalidAddress_ShouldThrow(string value)
    {
        var exception = Assert.Throws<ArgumentException>(() => new EmailAddress(value));

        Assert.Equal("value", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyValue_ShouldThrow(string value)
    {
        Assert.Throws<ArgumentException>(() => new EmailAddress(value));
    }

    [Fact]
    public void Constructor_WithNull_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() => new EmailAddress(null!));
    }

    [Fact]
    public void ValueEquality_WithSameValue_ShouldBeEqual()
    {
        Assert.Equal(new EmailAddress("user@domain.com"), new EmailAddress("user@domain.com"));
    }
}