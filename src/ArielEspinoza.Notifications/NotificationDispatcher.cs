using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArielEspinoza.Notifications;

/// <summary>
/// Sends notifications through every registered channel. A failing channel does not stop the others.
/// </summary>
/// <remarks>
/// <para>
/// The channels of a recipient run concurrently. Several recipients are sent one at a time, because channels may share
/// scoped services, such as a <c>DbContext</c>, that do not support concurrent use.
/// </para>
/// <para>
/// When every failure is a validation error they are aggregated into a <see cref="ValidationError"/>; otherwise the first
/// failure that is not a validation error is returned. An exception thrown by a channel becomes a
/// <c>Notifications.{Channel}.UnhandledException</c> failure, logged with the exception; its message does not include the
/// exception message, which may expose internal details. Cancellation propagates as
/// <see cref="OperationCanceledException"/>.
/// </para>
/// </remarks>
public sealed partial class NotificationDispatcher : INotificationDispatcher
{
    private readonly IReadOnlyList<INotificationChannel> _channels;
    private readonly ILogger _logger;

    /// <summary>Creates a dispatcher.</summary>
    /// <param name="channels">The registered channels.</param>
    /// <param name="logger">Logs the exceptions thrown by channels; nothing is logged when <see langword="null"/>.</param>
    public NotificationDispatcher(
        IEnumerable<INotificationChannel> channels,
        ILogger<NotificationDispatcher>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(channels);

        _channels = [.. channels];
        _logger = logger ?? NullLogger<NotificationDispatcher>.Instance;
    }

    /// <inheritdoc/>
    public async Task<Result> SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(notification);
        if (string.IsNullOrWhiteSpace(recipient.Id?.Value))
            throw new ArgumentException("The recipient has no Id: INotifiable.Id and its Value are required.", nameof(recipient));

        if (_channels.Count == 0)
            return Result.Success();

        var results = await Task.WhenAll(
            _channels.Select(channel => ExecuteChannelAsync(channel, recipient, notification, ct)));

        return Combine(results);
    }

    /// <inheritdoc/>
    public async Task<Result> SendAsync(
        IEnumerable<INotifiable> recipients,
        INotification notification,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        ArgumentNullException.ThrowIfNull(notification);

        if (_channels.Count == 0)
            return Result.Success();

        // One recipient at a time: channels may share scoped services, such as a DbContext, that do not support
        // concurrent use. The channels of each recipient still run concurrently.
        var results = new List<Result>();
        foreach (var recipient in recipients)
            results.Add(await SendAsync(recipient, notification, ct));

        return Combine(results);
    }

    // Validation failures are aggregated into a ValidationError. Any other failure wins, so infrastructure
    // errors are not reported as validation errors.
    private static Result Combine(IReadOnlyCollection<Result> results)
    {
        var errors = results.Where(r => r.IsFailure).SelectMany(r => r.Errors).ToArray();

        if (errors.Length == 0)
            return Result.Success();

        var firstNonValidation = errors.FirstOrDefault(e => e.Type != ErrorType.Validation);
        if (firstNonValidation is not null)
            return firstNonValidation;

        return errors.Length == 1 ? errors[0] : errors;
    }

    private async Task<Result> ExecuteChannelAsync(
        INotificationChannel channel,
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
    {
        try
        {
            return await channel.SendAsync(recipient, notification, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            LogChannelException(ex, channel.Name, recipient.Id.Value);
            return Error.Failure(
                $"Notifications.{channel.Name}.UnhandledException",
                $"An unexpected error occurred while sending the notification via channel '{channel.Name}' to recipient '{recipient.Id.Value}'.");
        }
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Notification channel '{Channel}' threw an exception for recipient '{RecipientId}'.")]
    private partial void LogChannelException(Exception exception, string channel, string recipientId);
}