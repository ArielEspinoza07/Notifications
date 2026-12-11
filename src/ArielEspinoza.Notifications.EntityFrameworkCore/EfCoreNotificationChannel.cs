using System.Text.Json;

using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>
/// Stores <see cref="IDatabaseNotification"/> notifications as <see cref="NotificationRecord"/> rows. Registered by
/// <see cref="NotificationBuilderExtensions.AddEntityFrameworkCore{TDbContext}"/>.
/// </summary>
/// <param name="store">Saves the records.</param>
/// <param name="options">Serialization and save options.</param>
public sealed class EfCoreNotificationChannel(
    INotificationStore store,
    IOptions<EfCoreNotificationOptions> options)
    : INotificationChannel<IDatabaseNotification>
{
    private readonly EfCoreNotificationOptions _options = options.Value;

    /// <inheritdoc/>
    public string Name => "Database";

    /// <summary>
    /// Stores the notification for the recipient, with its data serialized as JSON. Nothing is stored for an
    /// <see cref="IOnDemandNotifiable"/> recipient.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, the error of <see cref="IDatabaseNotification.ToDatabase"/>, a
    /// <c>Notifications.Database.EmptyKind</c> validation error when the payload has no kind, or the store failure.
    /// </returns>
    public async Task<Result> SendAsync(
        INotifiable recipient,
        IDatabaseNotification notification,
        CancellationToken ct = default)
    {
        // An on-demand recipient is an address, not a user: there is no inbox to store the notification in.
        if (recipient is IOnDemandNotifiable)
            return Result.Success();

        var payloadResult = notification.ToDatabase(recipient);
        if (payloadResult.IsFailure)
            return payloadResult.Error;

        var payload = payloadResult.Value;

        if (string.IsNullOrWhiteSpace(payload.Kind))
            return Error.Validation(
                "Notifications.Database.EmptyKind",
                "Database notification payload kind is required.");

        var record = new NotificationRecord
        {
            RecipientId = recipient.Id.Value,
            Kind = payload.Kind,
            DataJson = payload.Data is not null
                ? JsonSerializer.Serialize(payload.Data, _options.JsonSerializerOptions)
                : null,
            OccurredAt = payload.OccurredAt
        };

        return await store.SaveAsync(record, ct);
    }
}