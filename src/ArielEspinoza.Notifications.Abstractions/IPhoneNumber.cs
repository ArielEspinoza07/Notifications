namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A phone number in E.164 format. <see cref="PhoneNumber"/> is the validated implementation.</summary>
public interface IPhoneNumber
{
    /// <summary>The number in E.164 format, such as <c>+15550100</c>.</summary>
    string Value { get; }
}