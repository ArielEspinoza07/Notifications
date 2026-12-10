namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A <see cref="string"/> recipient identifier, such as an ASP.NET Core Identity user id.</summary>
public sealed record StringNotifiableIdentifier : INotifiableIdentifier
{
    /// <summary>Creates the identifier.</summary>
    /// <param name="id">The identifier.</param>
    /// <exception cref="ArgumentNullException"><paramref name="id"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="id"/> is empty or whitespace.</exception>
    public StringNotifiableIdentifier(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        Id = id;
    }

    /// <summary>The identifier.</summary>
    public string Id { get; }

    /// <summary>The identifier, as is.</summary>
    public string Value => Id;
}