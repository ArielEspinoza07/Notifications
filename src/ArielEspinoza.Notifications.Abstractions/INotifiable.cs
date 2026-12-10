namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// An entity that can receive notifications, such as a user or a customer. Entities usually implement
/// <see cref="INotifiable{TKey}"/>, which provides <see cref="Id"/> from their own key.
/// </summary>
public interface INotifiable
{
    /// <summary>Identifies the recipient in stored notifications and broadcast targets.</summary>
    INotifiableIdentifier Id { get; }
}

/// <summary>
/// An entity identified by its own key, such as a <see cref="Guid"/> or <see cref="int"/> primary key. The key is
/// converted to the <see cref="INotifiable.Id"/> the channels use, so the entity only declares its key.
/// </summary>
/// <remarks>
/// <see cref="Guid"/>, <see cref="int"/>, <see cref="long"/> and <see cref="string"/> keys are converted to
/// <see cref="GuidNotifiableIdentifier"/>, <see cref="IntNotifiableIdentifier"/>, <see cref="LongNotifiableIdentifier"/>
/// and <see cref="StringNotifiableIdentifier"/>. A key that implements <see cref="INotifiableIdentifier"/>, such as a
/// strongly typed id, is used as is. For other key types implement <see cref="INotifiableIdentifier"/> on the key, or
/// implement <see cref="INotifiable.Id"/> directly.
/// </remarks>
/// <typeparam name="TKey">The type of the entity key.</typeparam>
public interface INotifiable<out TKey> : INotifiable
    where TKey : notnull
{
    /// <summary>The entity key.</summary>
    new TKey Id { get; }

    /// <exception cref="InvalidOperationException">The key is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The key is an empty or whitespace <see cref="string"/>.</exception>
    /// <exception cref="NotSupportedException">The key type is not supported.</exception>
    INotifiableIdentifier INotifiable.Id => Id switch
    {
        INotifiableIdentifier identifier => identifier,
        Guid guid => new GuidNotifiableIdentifier(guid),
        int number => new IntNotifiableIdentifier(number),
        long number => new LongNotifiableIdentifier(number),
        string text => new StringNotifiableIdentifier(text),
        null => throw new InvalidOperationException($"The key of '{GetType().Name}' is null."),
        _ => throw new NotSupportedException(
            $"Key type '{typeof(TKey).Name}' of '{GetType().Name}' is not supported. Implement "
            + "INotifiableIdentifier on the key type, or implement INotifiable.Id."),
    };
}