namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// An on-demand email recipient: sends a mail notification to an address that is not a user of the application, e.g.
/// <c>dispatcher.SendAsync(new MailRoute(new EmailAddress("sales@example.com")), notification)</c>.
/// </summary>
public sealed record MailRoute : IMailNotifiable, IOnDemandNotifiable
{
    /// <summary>Creates a route to an email address.</summary>
    /// <param name="email">The address.</param>
    /// <exception cref="ArgumentNullException"><paramref name="email"/> is <see langword="null"/>.</exception>
    public MailRoute(IEmail email)
    {
        ArgumentNullException.ThrowIfNull(email);

        Email = email;
        Id = new StringNotifiableIdentifier($"mail:{email.Value}");
    }

    /// <summary>The identifier, <c>mail:</c> followed by the address; used in logs and error messages.</summary>
    public INotifiableIdentifier Id { get; }

    /// <inheritdoc/>
    public IEmail Email { get; }
}