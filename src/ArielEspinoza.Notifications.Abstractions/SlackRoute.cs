namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// An on-demand Slack recipient: posts a Slack notification to a channel that is not an entity of the application,
/// e.g. <c>dispatcher.SendAsync(new SlackRoute("#alerts"), notification)</c>.
/// </summary>
public sealed record SlackRoute : ISlackNotifiable, IOnDemandNotifiable
{
    /// <summary>Creates a route to a Slack channel.</summary>
    /// <param name="channel">A channel ID, a channel name such as <c>#alerts</c>, or a user ID.</param>
    /// <exception cref="ArgumentException"><paramref name="channel"/> is <see langword="null"/>, empty or whitespace.</exception>
    public SlackRoute(string channel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channel);

        SlackChannel = channel;
        Id = new StringNotifiableIdentifier($"slack:{channel}");
    }

    /// <summary>The identifier, <c>slack:</c> followed by the channel; used in logs and error messages.</summary>
    public INotifiableIdentifier Id { get; }

    /// <inheritdoc/>
    public string SlackChannel { get; }
}