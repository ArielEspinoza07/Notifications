using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.Slack;

// Typed HttpClient registered by AddSlack, with the Slack Web API as base address.
internal sealed partial class SlackSender : ISlackSender
{
    internal const string BaseAddress = "https://slack.com/api/";

    private readonly HttpClient _httpClient;
    private readonly SlackOptions _options;
    private readonly ILogger _logger;

    // Options are validated when built (see NotificationBuilderExtensions.AddSlack), so BotToken is set.
    public SlackSender(HttpClient httpClient, IOptions<SlackOptions> options, ILogger<SlackSender>? logger = null)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger ?? NullLogger<SlackSender>.Instance;
    }

    public async Task<Result> SendAsync(string channel, SlackMessage message, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);
        ArgumentNullException.ThrowIfNull(message);

        using var request = new HttpRequestMessage(HttpMethod.Post, "chat.postMessage")
        {
            Content = JsonContent.Create(new PostMessageRequest(channel, message.Text)),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.BotToken);

        try
        {
            using var response = await _httpClient.SendAsync(request, ct);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var retryAfter = response.Headers.RetryAfter?.Delta;
                LogRateLimited(channel, retryAfter);
                return Error.Failure(
                    "Notifications.Slack.RateLimited",
                    $"Slack rate limited the message to '{channel}'; retry after {retryAfter?.TotalSeconds ?? 1} seconds.");
            }

            if (!response.IsSuccessStatusCode)
            {
                LogUnexpectedStatus(channel, (int)response.StatusCode);
                return SendFailed(channel, $"Slack responded with HTTP {(int)response.StatusCode}.");
            }

            // Slack answers 200 even when it rejects the message: the outcome is in the body.
            var body = await response.Content.ReadFromJsonAsync<PostMessageResponse>(ct);
            if (body is not { Ok: true })
            {
                var error = body?.Error ?? "unknown_error";
                LogRejected(channel, error);
                return SendFailed(channel, $"Slack rejected it: {error}.");
            }

            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            // OperationCanceledException without a cancelled token is the HttpClient timeout.
            LogSendFailed(ex, channel);
            return SendFailed(channel, "Slack could not be reached.");
        }
    }

    private static Error SendFailed(string channel, string reason) =>
        Error.Failure("Notifications.Slack.SendFailed", $"Failed to post the Slack message to '{channel}'. {reason}");

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Failed to post a Slack message to '{Channel}'.")]
    private partial void LogSendFailed(Exception exception, string channel);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = "Slack rejected the message to '{Channel}': {SlackError}.")]
    private partial void LogRejected(string channel, string slackError);

    [LoggerMessage(EventId = 3, Level = LogLevel.Warning, Message = "Slack rate limited the message to '{Channel}'; retry after {RetryAfter}.")]
    private partial void LogRateLimited(string channel, TimeSpan? retryAfter);

    [LoggerMessage(EventId = 4, Level = LogLevel.Error, Message = "Slack responded with HTTP {StatusCode} to the message to '{Channel}'.")]
    private partial void LogUnexpectedStatus(string channel, int statusCode);

    private sealed record PostMessageRequest(
        [property: JsonPropertyName("channel")] string Channel,
        [property: JsonPropertyName("text")] string Text);

    private sealed record PostMessageResponse(
        [property: JsonPropertyName("ok")] bool Ok,
        [property: JsonPropertyName("error")] string? Error);
}