namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A recipient that can receive Slack messages.</summary>
/// <remarks>
/// Entities implement <see cref="ISlackNotifiable{TKey}"/>, so they only declare their key. To post to a team channel
/// that is not an entity, use <see cref="SlackRoute"/>.
/// </remarks>
public interface ISlackNotifiable : INotifiable
{
    /// <summary>
    /// Where the message goes: a channel ID such as <c>C0123456789</c>, a channel name such as <c>#alerts</c>, or a
    /// user ID such as <c>U0123456789</c> for a direct message from the app. The app must be in the channel.
    /// </summary>
    string SlackChannel { get; }
}

/// <summary>A Slack recipient identified by a key of type <typeparamref name="TKey"/>.</summary>
/// <typeparam name="TKey">The key type: <see cref="Guid"/>, <see cref="int"/>, <see cref="long"/> or <see cref="string"/>.</typeparam>
public interface ISlackNotifiable<out TKey> : ISlackNotifiable, INotifiable<TKey>
    where TKey : notnull;