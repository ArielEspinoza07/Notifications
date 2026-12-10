using MailKit.Security;

namespace ArielEspinoza.Notifications.MailKit;

public sealed class MailKitOptions
{
    public const string SectionName = "Notifications:MailKit";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public SecureSocketOptions SecureSocketOptions { get; set; } = SecureSocketOptions.StartTls;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromName { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
}