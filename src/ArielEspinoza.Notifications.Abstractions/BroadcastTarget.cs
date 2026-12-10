namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// Who receives a broadcast notification: a user, a group, a single connection or every client. A closed set:
/// channels such as SignalR handle each case.
/// </summary>
public abstract record BroadcastTarget
{
    /// <summary>Every connection of a user.</summary>
    /// <param name="UserId">The user identifier, as resolved by the real-time transport (e.g. SignalR's user id).</param>
    public sealed record User(Guid UserId) : BroadcastTarget;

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