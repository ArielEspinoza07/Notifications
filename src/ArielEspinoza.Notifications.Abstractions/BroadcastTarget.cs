namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// Who receives a broadcast notification: a user, a group, a single connection or every client. A closed set:
/// channels such as SignalR handle each case.
/// </summary>
public abstract record BroadcastTarget
{
    /// <summary>Every connection of a user.</summary>
    /// <param name="UserId">
    /// The user identifier, usually <see cref="INotifiable.Id"/>. Its <see cref="INotifiableIdentifier.Value"/> must match
    /// the id the real-time transport resolves for the user's connections (in SignalR, <c>IUserIdProvider</c>; by
    /// default the NameIdentifier claim).
    /// </param>
    public sealed record User(INotifiableIdentifier UserId) : BroadcastTarget;

    /// <summary>Every connection in a group.</summary>
    /// <param name="Name">The group name.</param>
    public sealed record Group(string Name) : BroadcastTarget;

    /// <summary>A single connection.</summary>
    /// <param name="ConnectionId">The connection identifier.</param>
    public sealed record Connection(string ConnectionId) : BroadcastTarget;

    /// <summary>Every connected client.</summary>
    public sealed record All : BroadcastTarget;

    private BroadcastTarget() { }
}