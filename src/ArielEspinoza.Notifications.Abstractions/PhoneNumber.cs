namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A valid phone number in E.164 format, such as <c>+14155550100</c>.</summary>
public sealed record PhoneNumber : IPhoneNumber
{
    /// <summary>Creates a phone number.</summary>
    /// <param name="value">
    /// A number in E.164 format: <c>+</c>, the country code and the subscriber number, 8 to 15 digits in total, without
    /// spaces, dashes or parentheses.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or not in E.164 format.</exception>
    public PhoneNumber(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!IsE164(value))
            throw new ArgumentException(
                $"'{value}' is not a phone number in E.164 format, such as '+14155550100'.",
                nameof(value));

        Value = value;
    }

    /// <inheritdoc/>
    public string Value { get; }

    /// <summary>Returns the number.</summary>
    /// <returns>The <see cref="Value"/>.</returns>
    public override string ToString() => Value;

    // "+", a country code that does not start with 0, and 8 to 15 digits in total.
    private static bool IsE164(string value)
    {
        if (value.Length is < 9 or > 16 || value[0] != '+' || value[1] == '0')
            return false;

        foreach (var c in value.AsSpan(1))
        {
            if (!char.IsAsciiDigit(c))
                return false;
        }

        return true;
    }
}