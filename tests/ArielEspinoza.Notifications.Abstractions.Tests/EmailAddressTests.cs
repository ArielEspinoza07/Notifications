using ArielEspinoza.Notifications.Abstractions;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class EmailAddressTests
{
    [Fact]
    public void ImplicitConversion_FromString_ShouldPreserveValue()
    {
        EmailAddress email = "ariel@example.com";

        Assert.Equal("ariel@example.com", email.Value);
        Assert.Equal("ariel@example.com", (string)email);
        Assert.Equal("ariel@example.com", email.ToString());
    }

    [Fact]
    public void ValueEquality_WithSameValue_ShouldBeEqual()
    {
        var first = new EmailAddress("user@domain.com");
        EmailAddress second = "user@domain.com";

        Assert.Equal(first, second);
    }
}