using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>
/// Reads and marks the stored notifications of a recipient. Every operation is scoped to the recipient identifier, so
/// one recipient cannot read or mark the notifications of another. Pass the identifier, e.g. from the user claims:
/// <c>new GuidNotifiableIdentifier(userId)</c>; loading the entity is not needed. Registered by
/// <see cref="NotificationBuilderExtensions.AddEntityFrameworkCore{TDbContext}"/>.
/// </summary>
/// <remarks>Database exceptions propagate: these are reads and updates the caller asked for, not channel sends.</remarks>
public interface INotificationInbox
{
    /// <summary>Gets the notifications of a recipient, most recent first.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="unreadOnly">Whether to return only unread notifications.</param>
    /// <param name="take">The maximum number of notifications to return; must be positive.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The notifications; empty when there are none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="take"/> is zero or negative.</exception>
    Task<IReadOnlyList<StoredNotification>> GetAsync(
        INotifiableIdentifier recipientId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken ct = default);

    /// <summary>Counts the unread notifications of a recipient, e.g. for a badge.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The number of unread notifications.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<int> CountUnreadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default);

    /// <summary>
    /// Marks a notification of the recipient as read. A notification already read keeps its original read time.
    /// </summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="notificationId">The <see cref="NotificationRecord.Id"/> of the notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, or a <c>Notifications.Database.NotFound</c> error when the recipient has no notification with that
    /// identifier, including when it belongs to another recipient.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<Result> MarkAsReadAsync(INotifiableIdentifier recipientId, Guid notificationId, CancellationToken ct = default);

    /// <summary>Marks every unread notification of the recipient as read, in a single update statement.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The number of notifications marked.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<int> MarkAllAsReadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default);
}