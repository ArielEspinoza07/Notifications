using System.Globalization;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>An <see cref="int"/> recipient identifier.</summary>
/// <param name="Id">The identifier.</param>
public sealed record IntNotifiableIdentifier(int Id) : INotifiableIdentifier
{
    /// <summary>The identifier formatted with the invariant culture.</summary>
    public string Value => Id.ToString(CultureInfo.InvariantCulture);
}