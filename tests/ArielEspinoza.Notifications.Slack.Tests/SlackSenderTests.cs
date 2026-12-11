using System.Net;
using System.Text;
using System.Text.Json;

using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.Slack.Tests;

public sealed class SlackSenderTests
{
    private readonly FakeLogger<SlackSender> _logger = new();

    [Fact]
    public async Task SendAsync_ShouldPostTheMessageWithTheBotToken()
    {
        var handler = new FakeHandler(_ => Json(HttpStatusCode.OK, """{"ok":true}"""));

        var result = await CreateSender(handler).SendAsync("#alerts", new SlackMessage("Order *42* failed"));

        Assert.True(result.IsSuccess);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://slack.com/api/chat.postMessage", request.Uri);
        Assert.Equal("Bearer xoxb-test", request.Authorization);
        using var body = JsonDocument.Parse(request.Body);
        Assert.Equal("#alerts", body.RootElement.GetProperty("channel").GetString());
        Assert.Equal("Order *42* failed", body.RootElement.GetProperty("text").GetString());
    }

    [Fact]
    public async Task SendAsync_WhenSlackRejectsTheMessage_ShouldReturnSendFailedWithTheSlackError()
    {
        var handler = new FakeHandler(_ => Json(HttpStatusCode.OK, """{"ok":false,"error":"channel_not_found"}"""));

        var result = await CreateSender(handler).SendAsync("#missing", new SlackMessage("Hi"));

        Assert.Equal("Notifications.Slack.SendFailed", result.Error.Code);
        Assert.Equal(ErrorType.Failure, result.Error.Type);
        Assert.Contains("channel_not_found", result.Error.Message, StringComparison.Ordinal);
        Assert.Equal(LogLevel.Error, Assert.Single(_logger.Collector.GetSnapshot()).Level);
    }

    [Fact]
    public async Task SendAsync_WhenRateLimited_ShouldReturnRateLimited()
    {
        var handler = new FakeHandler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(30));
            return response;
        });

        var result = await CreateSender(handler).SendAsync("#alerts", new SlackMessage("Hi"));

        Assert.Equal("Notifications.Slack.RateLimited", result.Error.Code);
        Assert.Contains("30 seconds", result.Error.Message, StringComparison.Ordinal);
        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Collector.GetSnapshot()).Level);
    }

    [Fact]
    public async Task SendAsync_WhenSlackReturnsAnErrorStatus_ShouldReturnSendFailed()
    {
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway));

        var result = await CreateSender(handler).SendAsync("#alerts", new SlackMessage("Hi"));

        Assert.Equal("Notifications.Slack.SendFailed", result.Error.Code);
        Assert.Contains("HTTP 502", result.Error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendAsync_WhenSlackCannotBeReached_ShouldReturnSendFailedAndLogTheException()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException("connection refused by 10.0.0.1"));

        var result = await CreateSender(handler).SendAsync("#alerts", new SlackMessage("Hi"));

        Assert.Equal("Notifications.Slack.SendFailed", result.Error.Code);
        Assert.DoesNotContain("10.0.0.1", result.Error.Message, StringComparison.Ordinal);
        var log = Assert.Single(_logger.Collector.GetSnapshot());
        Assert.IsType<HttpRequestException>(log.Exception);
    }

    [Fact]
    public async Task SendAsync_WhenTheRequestTimesOut_ShouldReturnSendFailed()
    {
        var handler = new FakeHandler(_ => throw new TaskCanceledException("timeout"));

        var result = await CreateSender(handler).SendAsync("#alerts", new SlackMessage("Hi"));

        Assert.Equal("Notifications.Slack.SendFailed", result.Error.Code);
    }

    [Fact]
    public async Task SendAsync_WhenCancelled_ShouldThrow()
    {
        var handler = new FakeHandler(_ => Json(HttpStatusCode.OK, """{"ok":true}"""));
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CreateSender(handler).SendAsync("#alerts", new SlackMessage("Hi"), cts.Token));
    }

    private SlackSender CreateSender(FakeHandler handler) =>
        new(
            new HttpClient(handler) { BaseAddress = new Uri(SlackSender.BaseAddress) },
            Options.Create(new SlackOptions { BotToken = "xoxb-test" }),
            _logger);

    private static HttpResponseMessage Json(HttpStatusCode status, string json) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed record CapturedRequest(HttpMethod Method, string? Uri, string? Authorization, string Body);

    private sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<CapturedRequest> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add(new CapturedRequest(
                request.Method, request.RequestUri?.ToString(), request.Headers.Authorization?.ToString(), body));
            return respond(request);
        }
    }
}