namespace ArielEspinoza.Notifications.SignalR;

/// <summary>Options of the SignalR channel.</summary>
public sealed class SignalRNotificationOptions
{
    /// <summary>The client method invoked with the payload. Defaults to <c>ReceiveNotification</c>.</summary>
    public string ClientMethodName { get; set; } = "ReceiveNotification";
}