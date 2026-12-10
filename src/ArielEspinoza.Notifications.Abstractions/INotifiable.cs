namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>An entity that can receive notifications, such as a user or a customer.</summary>
public interface INotifiable
{
    /// <summary>
    /// Identifies the recipient in stored notifications and broadcast targets, e.g.
    /// <c>INotifiableIdentifier INotifiable.Id =&gt; new GuidNotifiableIdentifier(Id);</c> for a <see cref="Guid"/> key.
    /// </summary>
    INotifiableIdentifier Id { get; }
}