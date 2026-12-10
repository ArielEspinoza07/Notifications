using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>Sends notifications through every registered channel.</summary>
public interface INotificationDispatcher
{
    /// <summary>Sends a notification to a recipient through every channel.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification; each channel skips it unless it implements that channel's interface.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success when every channel succeeds or skips the notification; the channel failures otherwise.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> or <paramref name="notification"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="recipient"/> has no <see cref="INotifiable.Id"/>, or its <see cref="INotifiableIdentifier.Value"/> is empty.</exception>
    Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default);

    /// <summary>Sends a notification to several recipients through every channel.</summary>
    /// <param name="recipients">The recipients.</param>
    /// <param name="notification">The notification; each channel skips it unless it implements that channel's interface.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success when every send succeeds; the failures of every recipient otherwise.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipients"/> or <paramref name="notification"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A recipient has no <see cref="INotifiable.Id"/>.</exception>
    Task<Result> SendAsync(IEnumerable<INotifiable> recipients, INotification notification, CancellationToken ct = default);
}