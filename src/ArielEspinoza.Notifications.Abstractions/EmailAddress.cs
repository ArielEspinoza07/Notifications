using System.Net.Mail;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A valid email address, such as <c>user@example.com</c>.</summary>
public sealed record EmailAddress : IEmail
{
    /// <summary>Creates an email address.</summary>
    /// <param name="value">A bare address: no display name (<c>Name &lt;a@b.com&gt;</c>) and no surrounding whitespace.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or not a valid email address.</exception>
    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // Only a bare address: no display name ("Name <a@b.com>") and no surrounding whitespace.
        if (!MailAddress.TryCreate(value, out var address) || address.Address != value)
            throw new ArgumentException($"'{value}' is not a valid email address.", nameof(value));

        Value = value;
    }

    /// <inheritdoc/>
    public string Value { get; }

    /// <summary>Returns the address.</summary>
    /// <returns>The <see cref="Value"/>.</returns>
    public override string ToString() => Value;
}