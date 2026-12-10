namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// A recipient that can receive email notifications. Entities usually implement <see cref="IMailNotifiable{TKey}"/>.
/// </summary>
public interface IMailNotifiable : INotifiable
{
    /// <summary>The address the email is sent to.</summary>
    IEmail Email { get; }
}

/// <summary>
/// A recipient of email notifications identified by its own key; see <see cref="INotifiable{TKey}"/> for the supported
/// key types.
/// </summary>
/// <typeparam name="TKey">The type of the entity key.</typeparam>
public interface IMailNotifiable<out TKey> : IMailNotifiable, INotifiable<TKey>
    where TKey : notnull;