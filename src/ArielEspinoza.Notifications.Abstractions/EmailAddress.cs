namespace ArielEspinoza.Notifications.Abstractions;

public readonly record struct EmailAddress(string Value) : IEmail
{
    public static implicit operator EmailAddress(string value) => new(value);
    public static implicit operator string(EmailAddress email) => email.Value;

    public override string ToString() => Value;
}