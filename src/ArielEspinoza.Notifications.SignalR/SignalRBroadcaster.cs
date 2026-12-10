using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.SignalR;

internal sealed partial class SignalRBroadcaster<THub> : ISignalRBroadcaster
    where THub : Hub
{
    private readonly IHubContext<THub> _hubContext;
    private readonly SignalRNotificationOptions _options;
    private readonly ILogger _logger;

    public SignalRBroadcaster(
        IHubContext<THub> hubContext,
        IOptions<SignalRNotificationOptions> options,
        ILogger<SignalRBroadcaster<THub>>? logger = null)
    {
        _hubContext = hubContext;
        _options = options.Value;
        _logger = logger ?? NullLogger<SignalRBroadcaster<THub>>.Instance;
    }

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
            LogBroadcastFailed(ex, _options.ClientMethodName);
            return Error.Failure(
                "Notifications.SignalR.BroadcastFailed",
                "Failed to broadcast the SignalR notification.");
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
                _hubContext.Clients.User(userId.ToString()).SendAsync(method, payload, ct),

            BroadcastTarget.Group(var groupName) =>
                _hubContext.Clients.Group(groupName).SendAsync(method, payload, ct),

            BroadcastTarget.Connection(var connectionId) =>
                _hubContext.Clients.Client(connectionId).SendAsync(method, payload, ct),

            BroadcastTarget.All =>
                _hubContext.Clients.All.SendAsync(method, payload, ct),

            _ => throw new ArgumentOutOfRangeException(nameof(target), target, "Unsupported broadcast target."),
        };

    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Failed to broadcast the SignalR notification to client method '{ClientMethod}'.")]
    private partial void LogBroadcastFailed(Exception exception, string clientMethod);
}