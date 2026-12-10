using System.Text.Json;

using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public sealed class EfCoreNotificationChannel(
    INotificationStore store,
    IOptions<EfCoreNotificationOptions> options)
    : INotificationChannel<IDatabaseNotification>
{
    private readonly EfCoreNotificationOptions _options = options.Value;

    public string Name => "Database";

    public async Task<Result> SendAsync(
        INotifiable recipient,
        IDatabaseNotification notification,
        CancellationToken ct = default)
    {
        var payload = notification.ToDatabase(recipient);

        if (string.IsNullOrWhiteSpace(payload.Kind))
            return Error.Validation(
                "Notifications.Database.EmptyKind",
                "Database notification payload kind is required.");

        var record = new NotificationRecord
        {
            RecipientId = recipient.Id,
            Kind = payload.Kind,
            DataJson = payload.Data is not null
                ? JsonSerializer.Serialize(payload.Data, _options.JsonSerializerOptions)
                : null,
            OccurredAt = payload.OccurredAt
        };

        return await store.SaveAsync(record, ct);
    }
}