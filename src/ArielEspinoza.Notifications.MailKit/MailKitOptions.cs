using MailKit.Security;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>SMTP settings of the MailKit channel. <see cref="Host"/> and <see cref="FromAddress"/> are required.</summary>
public sealed class MailKitOptions
{
    /// <summary>Suggested configuration section: <c>Notifications:MailKit</c>.</summary>
    public const string SectionName = "Notifications:MailKit";

    /// <summary>The SMTP server host name, such as <c>smtp.example.com</c>.</summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>The SMTP server port. Defaults to 587.</summary>
    public int Port { get; set; } = 587;

    /// <summary>How the connection is secured. Defaults to <see cref="SecureSocketOptions.StartTls"/>.</summary>
    public SecureSocketOptions SecureSocketOptions { get; set; } = SecureSocketOptions.StartTls;

    /// <summary>The user name; no authentication when empty.</summary>
    public string? Username { get; set; }

    /// <summary>The password.</summary>
    public string? Password { get; set; }

    /// <summary>The sender display name.</summary>
    public string FromName { get; set; } = string.Empty;

    /// <summary>The sender address.</summary>
    public string FromAddress { get; set; } = string.Empty;
}