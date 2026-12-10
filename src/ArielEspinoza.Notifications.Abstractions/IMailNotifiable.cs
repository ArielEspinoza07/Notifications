namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A recipient that can receive email notifications.</summary>
public interface IMailNotifiable : INotifiable
{
    /// <summary>The address the email is sent to.</summary>
    IEmail Email { get; }
}