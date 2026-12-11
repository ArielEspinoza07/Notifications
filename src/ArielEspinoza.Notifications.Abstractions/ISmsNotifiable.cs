namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// A recipient that can receive SMS notifications. Entities usually implement <see cref="ISmsNotifiable{TKey}"/>.
/// </summary>
public interface ISmsNotifiable : INotifiable
{
    /// <summary>The number the SMS is sent to.</summary>
    IPhoneNumber Phone { get; }
}

/// <summary>
/// A recipient of SMS notifications identified by its own key; see <see cref="INotifiable{TKey}"/> for the supported key
/// types.
/// </summary>
/// <typeparam name="TKey">The type of the entity key.</typeparam>
public interface ISmsNotifiable<out TKey> : ISmsNotifiable, INotifiable<TKey>
    where TKey : notnull;