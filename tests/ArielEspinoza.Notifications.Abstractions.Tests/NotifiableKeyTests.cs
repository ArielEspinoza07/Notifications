namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class NotifiableKeyTests
{
    [Fact]
    public void Id_WithGuidKey_ShouldBeAGuidIdentifier()
    {
        var key = Guid.NewGuid();

        INotifiable notifiable = new Entity<Guid>(key);

        Assert.Equal(new GuidNotifiableIdentifier(key), notifiable.Id);
    }

    [Fact]
    public void Id_WithNumericKeys_ShouldBeNumericIdentifiers()
    {
        Assert.Equal(new IntNotifiableIdentifier(42), ((INotifiable)new Entity<int>(42)).Id);
        Assert.Equal(new LongNotifiableIdentifier(42L), ((INotifiable)new Entity<long>(42L)).Id);
    }

    [Fact]
    public void Id_WithStringKey_ShouldBeAStringIdentifier()
    {
        INotifiable notifiable = new Entity<string>("user-42");

        Assert.Equal(new StringNotifiableIdentifier("user-42"), notifiable.Id);
    }

    [Fact]
    public void Id_WithStronglyTypedKey_ShouldUseTheKeyAsIs()
    {
        var key = new UserId(7);

        INotifiable notifiable = new Entity<UserId>(key);

        Assert.Same(key, notifiable.Id);
        Assert.Equal("user-7", notifiable.Id.Value);
    }

    [Fact]
    public void Id_WithUnsupportedKeyType_ShouldThrowNotSupportedException()
    {
        INotifiable notifiable = new Entity<short>(1);

        var exception = Assert.Throws<NotSupportedException>(() => notifiable.Id);

        Assert.Contains("'Int16'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("INotifiableIdentifier", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Id_WithNullKey_ShouldThrowInvalidOperationException()
    {
        INotifiable notifiable = new Entity<string>(null!);

        Assert.Throws<InvalidOperationException>(() => notifiable.Id);
    }

    [Fact]
    public void MailNotifiable_WithKey_ShouldBeAMailRecipientWithTheConvertedId()
    {
        var key = Guid.NewGuid();

        IMailNotifiable recipient = new Customer(key);

        Assert.Equal(key.ToString(), recipient.Id.Value);
        Assert.Equal("customer@example.com", recipient.Email.Value);
    }

    [Fact]
    public void Entity_WithSeveralCapabilities_ShouldExposeTheSameId()
    {
        var customer = new Customer(Guid.NewGuid());

        Assert.Equal(((IMailNotifiable)customer).Id, ((ISmsNotifiable)customer).Id);
        Assert.Equal(((IMailNotifiable)customer).Id, ((ISlackNotifiable)customer).Id);
    }

    private sealed record Entity<TKey>(TKey Id) : INotifiable<TKey>
        where TKey : notnull;

    private sealed record UserId(int Number) : INotifiableIdentifier
    {
        public string Value => $"user-{Number}";
    }

    // A capability of a custom channel, declared with the same pattern as IMailNotifiable<TKey>.
    private interface ISmsNotifiable : INotifiable
    {
        string Phone { get; }
    }

    private interface ISmsNotifiable<out TKey> : ISmsNotifiable, INotifiable<TKey>
        where TKey : notnull;

    private sealed record Customer(Guid Id) : IMailNotifiable<Guid>, ISmsNotifiable<Guid>, ISlackNotifiable<Guid>
    {
        public string SlackChannel => "#customer-success";
        public IEmail Email { get; } = new EmailAddress("customer@example.com");
        public string Phone => "+15550100";
    }
}