using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.SignalR;

internal sealed class SignalRBroadcaster<THub>(
    IHubContext<THub> hubContext,
    IOptions<SignalRNotificationOptions> options) : ISignalRBroadcaster
    where THub : Hub
{
    private readonly SignalRNotificationOptions _options = options.Value;

    public async Task<Result> BroadcastAsync(
        IEnumerable<BroadcastTarget> targets,
        IBroadcastNotificationPayload payload,
        CancellationToken ct = default)
    {
        try
        {
            var tasks = targets.Select(target => SendToTargetAsync(target, payload, ct));
            await Task.WhenAll(tasks);

            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                "Notifications.SignalR.BroadcastFailed",
                $"Failed to broadcast SignalR notification: {ex.Message}");
        }
    }

    private Task SendToTargetAsync(
        BroadcastTarget target,
        IBroadcastNotificationPayload payload,
        CancellationToken ct)
    {
        var method = _options.ClientMethodName;

        return target switch
        {
            BroadcastTarget.User(var userId) =>
                hubContext.Clients.User(userId.ToString()).SendAsync(method, payload, ct),

            BroadcastTarget.Group(var groupName) =>
                hubContext.Clients.Group(groupName).SendAsync(method, payload, ct),

            BroadcastTarget.Connection(var connectionId) =>
                hubContext.Clients.Client(connectionId).SendAsync(method, payload, ct),

            BroadcastTarget.All =>
                hubContext.Clients.All.SendAsync(method, payload, ct),

            _ => throw new ArgumentOutOfRangeException(nameof(target), target, "Unsupported broadcast target."),
        };

    }
}