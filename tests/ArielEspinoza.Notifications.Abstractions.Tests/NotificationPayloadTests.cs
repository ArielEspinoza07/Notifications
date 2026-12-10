using System.Text.Json;

using ArielEspinoza.Notifications.Abstractions.Payloads;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class NotificationPayloadTests
{
    [Fact]
    public async Task BroadcastPayload_OccurredAt_ShouldBeFixedWhenCreated()
    {
        var before = DateTimeOffset.UtcNow;
        var payload = new BroadcastNotificationPayload("Title");
        var first = payload.OccurredAt;
        await Task.Delay(20);

        Assert.Equal(first, payload.OccurredAt);
        Assert.InRange(first, before, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void BroadcastPayload_SerializedByRuntimeType_ShouldIncludeOccurredAt()
    {
        // SignalR serializes the payload by its runtime type, not through the interface.
        var payload = new BroadcastNotificationPayload("Title");

        using var json = JsonDocument.Parse(JsonSerializer.Serialize<object>(payload));

        Assert.Equal(payload.OccurredAt, json.RootElement.GetProperty("OccurredAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task DatabasePayload_OccurredAt_ShouldBeFixedWhenCreated()
    {
        var payload = new DatabaseNotificationPayload("Kind");
        var first = payload.OccurredAt;
        await Task.Delay(20);

        Assert.Equal(first, payload.OccurredAt);
    }

    [Fact]
    public void DatabasePayload_OccurredAt_CanBeSet()
    {
        var occurredAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

        var payload = new DatabaseNotificationPayload("Kind") { OccurredAt = occurredAt };

        Assert.Equal(occurredAt, payload.OccurredAt);
    }
}