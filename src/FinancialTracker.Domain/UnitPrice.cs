using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FinancialTracker.Domain;

/// <summary>
/// Represents an immutable nonnegative per-unit security price with up to eight decimal places.
/// </summary>
public sealed record UnitPrice : IComparable<UnitPrice>
{
    private const int MaximumFractionalDigits = 8;

    /// <summary>
    /// Initializes a validated unit price.
    /// </summary>
    /// <param name="price">The nonnegative price with no more than eight fractional digits.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for negative prices or prices with more than eight fractional digits.</exception>
    public UnitPrice(decimal price)
    {
        if (price < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "UnitPrice cannot be negative.");
        }

        if (GetFractionalDigitCount(price) > MaximumFractionalDigits)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "UnitPrice cannot contain more than eight fractional digits.");
        }

        Price = price;
    }

    /// <summary>
    /// Gets the exact nonnegative unit price.
    /// </summary>
    public decimal Price { get; }

    /// <summary>
    /// Creates a validated unit price.
    /// </summary>
    public static UnitPrice Create(decimal price)
    {
        return new UnitPrice(price);
    }

    /// <summary>
    /// Attempts to create a validated unit price.
    /// </summary>
    public static bool TryCreate(decimal price, [NotNullWhen(true)] out UnitPrice? unitPrice)
    {
        try
        {
            unitPrice = new UnitPrice(price);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            unitPrice = null;
            return false;
        }
    }

    /// <summary>
    /// Compares this price with another price.
    /// </summary>
    public int CompareTo(UnitPrice? other)
    {
        return other is null ? 1 : Price.CompareTo(other.Price);
    }

    /// <summary>
    /// Returns the canonical base-10 price text.
    /// </summary>
    public override string ToString()
    {
        return Price == 0m
            ? "0"
            : Price.ToString("0.################", CultureInfo.InvariantCulture);
    }

    /// <summary>Determines whether the left value is greater than the right value.</summary>
    public static bool operator >(UnitPrice left, UnitPrice right) => left.CompareTo(right) > 0;

    /// <summary>Determines whether the left value is less than the right value.</summary>
    public static bool operator <(UnitPrice left, UnitPrice right) => left.CompareTo(right) < 0;

    /// <summary>Determines whether the left value is greater than or equal to the right value.</summary>
    public static bool operator >=(UnitPrice left, UnitPrice right) => left.CompareTo(right) >= 0;

    /// <summary>Determines whether the left value is less than or equal to the right value.</summary>
    public static bool operator <=(UnitPrice left, UnitPrice right) => left.CompareTo(right) <= 0;

    private static int GetFractionalDigitCount(decimal value)
    {
        var bits = decimal.GetBits(value);
        return (bits[3] >> 16) & 0xFF;
    }
}
