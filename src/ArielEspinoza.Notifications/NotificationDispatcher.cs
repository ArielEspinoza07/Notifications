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

        var results = await Task.WhenAll(
            _channels.Select(channel => ExecuteChannelAsync(channel, recipient, notification, ct)));

        return Combine(results);
    }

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
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                $"Notifications.{channel.Name}.UnhandledException",
                $"An unexpected error occurred while sending notification via channel '{channel.Name}' to recipient '{recipient.Id}': {ex.Message}");
        }
    }
}