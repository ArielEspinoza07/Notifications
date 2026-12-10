namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>An email address. <see cref="EmailAddress"/> is the validated implementation.</summary>
public interface IEmail
{
    /// <summary>The address, such as <c>user@example.com</c>.</summary>
    string Value { get; }
}