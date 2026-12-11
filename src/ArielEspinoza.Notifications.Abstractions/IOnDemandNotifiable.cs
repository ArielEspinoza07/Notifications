namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// A recipient that is only an address, such as <see cref="MailRoute"/>, rather than an entity of the application.
/// Use one to notify someone who is not a user, such as a team channel or the address of a contact form.
/// </summary>
/// <remarks>
/// Channels that keep state per recipient skip on-demand recipients: the database channel does not store a notification
/// for them and the SignalR channel does not broadcast to them. Channels that deliver to an address, such as mail, send
/// as usual. A custom channel decides for itself; check for this interface to skip them.
/// </remarks>
public interface IOnDemandNotifiable : INotifiable;