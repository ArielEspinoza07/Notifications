namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// Identifies a recipient. Use <see cref="GuidNotifiableIdentifier"/>, <see cref="IntNotifiableIdentifier"/>, <see cref="LongNotifiableIdentifier"/>
/// or <see cref="StringNotifiableIdentifier"/>, or implement it for your own identifier type.
/// </summary>
public interface INotifiableIdentifier
{
    /// <summary>
    /// The identifier as text, used to store notifications and as the SignalR user id. Must not be empty and must be
    /// the same every time for the same recipient.
    /// </summary>
    string Value { get; }
}