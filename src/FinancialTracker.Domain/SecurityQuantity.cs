using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FinancialTracker.Domain;

/// <summary>
/// Represents an immutable nonnegative security quantity with up to eight decimal places.
/// </summary>
public sealed record SecurityQuantity : IComparable<SecurityQuantity>
{
    private const int MaximumFractionalDigits = 8;

    /// <summary>
    /// Initializes a validated security quantity.
    /// </summary>
    /// <param name="quantity">The nonnegative quantity with no more than eight fractional digits.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for negative quantities or quantities with more than eight fractional digits.</exception>
    public SecurityQuantity(decimal quantity)
    {
        if (quantity < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "SecurityQuantity cannot be negative.");
        }

        if (GetFractionalDigitCount(quantity) > MaximumFractionalDigits)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "SecurityQuantity cannot contain more than eight fractional digits.");
        }

        Quantity = quantity;
    }

    /// <summary>
    /// Gets the exact nonnegative security quantity.
    /// </summary>
    public decimal Quantity { get; }

    /// <summary>
    /// Creates a validated security quantity.
    /// </summary>
    public static SecurityQuantity Create(decimal quantity)
    {
        return new SecurityQuantity(quantity);
    }

    /// <summary>
    /// Attempts to create a validated security quantity.
    /// </summary>
    public static bool TryCreate(decimal quantity, [NotNullWhen(true)] out SecurityQuantity? securityQuantity)
    {
        try
        {
            securityQuantity = new SecurityQuantity(quantity);
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            securityQuantity = null;
            return false;
        }
    }

    /// <summary>
    /// Compares this quantity with another quantity.
    /// </summary>
    public int CompareTo(SecurityQuantity? other)
    {
        return other is null ? 1 : Quantity.CompareTo(other.Quantity);
    }

    /// <summary>
    /// Returns the canonical base-10 quantity text.
    /// </summary>
    public override string ToString()
    {
        return Quantity == 0m
            ? "0"
            : Quantity.ToString("0.################", CultureInfo.InvariantCulture);
    }

    /// <summary>Determines whether the left value is greater than the right value.</summary>
    public static bool operator >(SecurityQuantity left, SecurityQuantity right) => left.CompareTo(right) > 0;

    /// <summary>Determines whether the left value is less than the right value.</summary>
    public static bool operator <(SecurityQuantity left, SecurityQuantity right) => left.CompareTo(right) < 0;

    /// <summary>Determines whether the left value is greater than or equal to the right value.</summary>
    public static bool operator >=(SecurityQuantity left, SecurityQuantity right) => left.CompareTo(right) >= 0;

    /// <summary>Determines whether the left value is less than or equal to the right value.</summary>
    public static bool operator <=(SecurityQuantity left, SecurityQuantity right) => left.CompareTo(right) <= 0;

    private static int GetFractionalDigitCount(decimal value)
    {
        var bits = decimal.GetBits(value);
        return (bits[3] >> 16) & 0xFF;
    }
}
