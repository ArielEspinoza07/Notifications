using System.Globalization;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A <see cref="long"/> recipient identifier.</summary>
/// <param name="Id">The identifier.</param>
public sealed record LongNotifiableIdentifier(long Id) : INotifiableIdentifier
{
    /// <summary>The identifier formatted with the invariant culture.</summary>
    public string Value => Id.ToString(CultureInfo.InvariantCulture);
}