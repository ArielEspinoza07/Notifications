namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>An entity that can receive notifications, such as a user or a customer.</summary>
public interface INotifiable
{
    /// <summary>Identifies the recipient, e.g. in stored notifications and in broadcast targets.</summary>
    Guid Id { get; }
}