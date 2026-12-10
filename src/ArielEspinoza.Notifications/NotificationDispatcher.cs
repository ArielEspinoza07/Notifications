using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications;

public sealed class NotificationDispatcher(IEnumerable<INotificationChannel> channels) : INotificationDispatcher
{
    private readonly IReadOnlyList<INotificationChannel> _channels = [.. channels];

    public async Task<Result> SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(notification);

        if (_channels.Count == 0)
            return Result.Success();

        var tasks = _channels.Select(channel => ExecuteChannelAsync(channel, recipient, notification, ct));
        var results = await Task.WhenAll(tasks);

        var errors = results
            .Where(r => r.IsFailure)
            .Select(r => r.Error)
            .ToArray();

        return errors.Length switch
        {
            0 => Result.Success(),
            1 => errors[0],
            _ => errors
        };
    }

    public async Task<Result> SendAsync(
        IEnumerable<INotifiable> recipients,
        INotification notification,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        ArgumentNullException.ThrowIfNull(notification);

        var recipientList = recipients as IReadOnlyList<INotifiable> ?? [.. recipients];

        if (recipientList.Count == 0 || _channels.Count == 0)
            return Result.Success();

        var tasks = recipientList.Select(recipient => SendAsync(recipient, notification, ct));
        var results = await Task.WhenAll(tasks);

        var errors = results
            .Where(r => r.IsFailure)
            .SelectMany(r => r.Error is ValidationError validationError
                ? validationError.Errors
                : [r.Error])
            .ToArray();

        return errors.Length switch
        {
            0 => Result.Success(),
            1 => errors[0],
            _ => errors
        };
    }

    private static async Task<Result> ExecuteChannelAsync(
        INotificationChannel channel,
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
    {
        try
        {
            return await channel.SendAsync(recipient, notification, ct);
        }
        catch (Exception ex)
        {
            return Error.Failure(
                $"Notifications.{channel.Name}.UnhandleException",
                $"An unexpected error occurred while sending notification via channel '{channel.Name}' to recipient '{recipient.Id}': {ex.Message}");
        }
    }
}