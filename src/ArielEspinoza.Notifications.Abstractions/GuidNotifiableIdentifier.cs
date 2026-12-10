namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A <see cref="Guid"/> recipient identifier.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GuidNotifiableIdentifier(Guid Id) : INotifiableIdentifier
{
    /// <summary>The identifier in the default format, e.g. <c>0f8fad5b-d9cb-469f-a165-70867728950e</c>.</summary>
    public string Value => Id.ToString();
}