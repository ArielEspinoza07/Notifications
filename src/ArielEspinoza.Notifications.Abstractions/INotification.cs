namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// A notification. Implement the interfaces of the channels it is sent through: <see cref="IMailNotification"/>,
/// <see cref="IDatabaseNotification"/>, <see cref="IBroadcastNotification"/> or your own.
/// </summary>
public interface INotification;