using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// Reads and marks the stored notifications of a recipient. Every operation is scoped to the recipient identifier, so
/// one recipient cannot read or mark the notifications of another. Pass the identifier, e.g. from the user claims:
/// <c>new GuidNotifiableIdentifier(userId)</c>; loading the entity is not needed. Implemented by a store package, such as
/// <c>ArielEspinoza.Notifications.EntityFrameworkCore</c> (registered by <c>AddEntityFrameworkCore</c>).
/// </summary>
/// <remarks>
/// Every operation returns a <see cref="Result"/>: a storage failure is a <c>Notifications.Database.InboxFailed</c>
/// failure, logged with the exception; its message does not include the exception message. Cancellation propagates as
/// <see cref="OperationCanceledException"/>, and invalid arguments throw.
/// </remarks>
public interface INotificationInbox
{
    /// <summary>Gets the notifications of a recipient, most recent first.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="unreadOnly">Whether to return only unread notifications.</param>
    /// <param name="take">The maximum number of notifications to return; must be positive.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The notifications, empty when there are none, or an <c>InboxFailed</c> failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="take"/> is zero or negative.</exception>
    Task<Result<IReadOnlyList<StoredNotification>>> GetAsync(
        INotifiableIdentifier recipientId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken ct = default);

    /// <summary>Counts the unread notifications of a recipient, e.g. for a badge.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The number of unread notifications, or an <c>InboxFailed</c> failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<Result<int>> CountUnreadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default);

    /// <summary>
    /// Marks a notification of the recipient as read. A notification already read keeps its original read time.
    /// </summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="notificationId">The <see cref="StoredNotification.Id"/> of the notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, or a <c>Notifications.Database.NotFound</c> error when the recipient has no notification with that
    /// identifier, including when it belongs to another recipient, or an <c>InboxFailed</c> failure.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<Result> MarkAsReadAsync(INotifiableIdentifier recipientId, Guid notificationId, CancellationToken ct = default);

    /// <summary>Marks every unread notification of the recipient as read, in a single update statement.</summary>
    /// <param name="recipientId">The <see cref="INotifiable.Id"/> of the recipient.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>The number of notifications marked, or an <c>InboxFailed</c> failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipientId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipientId"/> has an empty value.</exception>
    Task<Result<int>> MarkAllAsReadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default);
}