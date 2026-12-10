namespace ArielEspinoza.Notifications.Abstractions;

public abstract record BroadcastTarget
{
    public sealed record User(Guid UserId) : BroadcastTarget;
    public sealed record Group(string Name) : BroadcastTarget;
    public sealed record Connection(string ConnectionId) : BroadcastTarget;
    public sealed record All : BroadcastTarget;

    private BroadcastTarget() { }
}