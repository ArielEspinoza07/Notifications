using System.Net.Mail;

namespace ArielEspinoza.Notifications.Abstractions;

public sealed record EmailAddress : IEmail
{
    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // Only a bare address: no display name ("Name <a@b.com>") and no surrounding whitespace.
        if (!MailAddress.TryCreate(value, out var address) || address.Address != value)
            throw new ArgumentException($"'{value}' is not a valid email address.", nameof(value));

        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;
}