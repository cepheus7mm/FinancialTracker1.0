using System.Diagnostics.CodeAnalysis;

namespace FinancialTracker.Domain;

/// <summary>
/// Represents an immutable, normalized currency identity. This value object identifies
/// a currency and does not perform conversion or presentation formatting.
/// </summary>
public sealed record CurrencyCode
{
    private const int MaximumCodeLength = 3;

    /// <summary>
    /// Initializes a supported currency code. Unsupported or malformed codes are rejected.
    /// </summary>
    /// <param name="code">The currency code to normalize and validate.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="code"/> is not a supported currency code.</exception>
    public CurrencyCode(string code)
    {
        if (!TryNormalize(code, out var normalized))
        {
            throw new ArgumentException("The currency code must be three ASCII letters and supported.", nameof(code));
        }

        Code = normalized;
    }

    /// <summary>
    /// Gets the canonical uppercase currency code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Creates a normalized, supported currency code.
    /// </summary>
    /// <param name="code">The currency code to validate.</param>
    /// <returns>The validated currency code.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="code"/> is unsupported or malformed.</exception>
    public static CurrencyCode Create(string code)
    {
        return new CurrencyCode(code);
    }

    /// <summary>
    /// Attempts to create a normalized, supported currency code.
    /// </summary>
    /// <param name="code">The currency code to validate.</param>
    /// <param name="currencyCode">The validated code, or null when validation fails.</param>
    /// <returns><see langword="true"/> when the code is valid; otherwise <see langword="false"/>.</returns>
    public static bool TryCreate(string? code, [NotNullWhen(true)] out CurrencyCode? currencyCode)
    {
        if (!TryNormalize(code, out var normalized))
        {
            currencyCode = null;
            return false;
        }

        currencyCode = new CurrencyCode(normalized);
        return true;
    }

    /// <summary>
    /// Returns the canonical currency-code text.
    /// </summary>
    /// <returns>The uppercase currency code.</returns>
    public override string ToString()
    {
        return Code;
    }

    private static bool TryNormalize(string? code, [NotNullWhen(true)] out string? normalized)
    {
        if (code is null || code.Length != MaximumCodeLength)
        {
            normalized = null;
            return false;
        }

        Span<char> characters = stackalloc char[MaximumCodeLength];
        for (var index = 0; index < MaximumCodeLength; index++)
        {
            var character = code[index];
            if (character is >= 'a' and <= 'z')
            {
                character = (char)(character - 'a' + 'A');
            }

            if (character is < 'A' or > 'Z')
            {
                normalized = null;
                return false;
            }

            characters[index] = character;
        }

        normalized = new string(characters);
        if (!string.Equals(normalized, "USD", StringComparison.Ordinal))
        {
            normalized = null;
            return false;
        }

        return true;
    }
}
