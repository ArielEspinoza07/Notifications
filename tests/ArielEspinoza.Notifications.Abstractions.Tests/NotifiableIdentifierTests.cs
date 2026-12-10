using System.Globalization;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class NotifiableIdentifierTests
{
    [Fact]
    public void GuidIdentifier_Value_ShouldBeTheDefaultGuidFormat()
    {
        var id = Guid.NewGuid();

        Assert.Equal(id.ToString("D"), new GuidNotifiableIdentifier(id).Value);
    }

    [Fact]
    public void NumericIdentifiers_Value_ShouldNotDependOnTheCurrentCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            // Swedish formats negative numbers with U+2212 MINUS SIGN instead of '-'.
            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");

            Assert.Equal("-5", new IntNotifiableIdentifier(-5).Value);
            Assert.Equal("-5000000000", new LongNotifiableIdentifier(-5_000_000_000).Value);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void StringIdentifier_Value_ShouldBeTheIdAsIs()
    {
        Assert.Equal("user-42", new StringNotifiableIdentifier("user-42").Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void StringIdentifier_WithEmptyId_ShouldThrow(string id)
    {
        Assert.Throws<ArgumentException>(() => new StringNotifiableIdentifier(id));
    }

    [Fact]
    public void Identifiers_WithTheSameId_ShouldBeEqual()
    {
        var id = Guid.NewGuid();

        Assert.Equal(new GuidNotifiableIdentifier(id), new GuidNotifiableIdentifier(id));
        Assert.Equal(new StringNotifiableIdentifier("a"), new StringNotifiableIdentifier("a"));
        Assert.Equal(new IntNotifiableIdentifier(1), new IntNotifiableIdentifier(1));
    }
}