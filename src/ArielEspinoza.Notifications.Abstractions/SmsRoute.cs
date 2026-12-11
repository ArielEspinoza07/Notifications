namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// An on-demand SMS recipient: sends an SMS notification to a number that is not a user of the application, e.g.
/// <c>dispatcher.SendAsync(new SmsRoute(new PhoneNumber("+14155550100")), notification)</c>.
/// </summary>
public sealed record SmsRoute : ISmsNotifiable, IOnDemandNotifiable
{
    /// <summary>Creates a route to a phone number.</summary>
    /// <param name="phone">The number.</param>
    /// <exception cref="ArgumentNullException"><paramref name="phone"/> is <see langword="null"/>.</exception>
    public SmsRoute(IPhoneNumber phone)
    {
        ArgumentNullException.ThrowIfNull(phone);

        Phone = phone;
        Id = new StringNotifiableIdentifier($"sms:{phone.Value}");
    }

    /// <summary>The identifier, <c>sms:</c> followed by the number; used in logs and error messages.</summary>
    public INotifiableIdentifier Id { get; }

    /// <inheritdoc/>
    public IPhoneNumber Phone { get; }
}