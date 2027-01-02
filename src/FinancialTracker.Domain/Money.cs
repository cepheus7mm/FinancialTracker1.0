using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FinancialTracker.Domain;

/// <summary>
/// Represents an immutable, nonnegative monetary magnitude in an exact decimal currency.
/// Money has at most two decimal places and has no account-effect semantics.
/// </summary>
public sealed record Money : IComparable<Money>
{
    private const decimal MaximumCents = 9_223_372_036_854_775_807m;

    /// <summary>
    /// Initializes a validated monetary amount.
    /// </summary>
    /// <param name="amount">The nonnegative amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the amount.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for negative, fractional-cent, or out-of-range amounts.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="currency"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="currency"/> is unsupported.</exception>
    public Money(decimal amount, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        ValidateCurrency(currency);

        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Money cannot be negative.");
        }

        decimal cents;
        try
        {
            cents = amount * 100m;
        }
        catch (OverflowException)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount exceeds the permitted monetary range.");
        }

        if (cents != decimal.Truncate(cents))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Money cannot contain fractional cents.");
        }

        if (cents > MaximumCents)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount exceeds the permitted monetary range.");
        }

        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Gets the exact nonnegative monetary amount.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency identity of the amount.
    /// </summary>
    public CurrencyCode Currency { get; }

    /// <summary>
    /// Creates a validated monetary amount.
    /// </summary>
    /// <param name="amount">The nonnegative amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the amount.</param>
    /// <returns>The validated money value.</returns>
    public static Money Create(decimal amount, CurrencyCode currency)
    {
        return new Money(amount, currency);
    }

    /// <summary>
    /// Attempts to create a validated monetary amount.
    /// </summary>
    /// <param name="amount">The nonnegative amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the amount.</param>
    /// <param name="money">The validated value, or null when validation fails.</param>
    /// <returns><see langword="true"/> when the value is valid; otherwise <see langword="false"/>.</returns>
    public static bool TryCreate(decimal amount, CurrencyCode? currency, [NotNullWhen(true)] out Money? money)
    {
        try
        {
            money = new Money(amount, currency!);
            return true;
        }
        catch (ArgumentException)
        {
            money = null;
            return false;
        }
        catch (OverflowException)
        {
            money = null;
            return false;
        }
    }

    /// <summary>
    /// Adds two monetary values with identical currencies.
    /// </summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns>The exact sum.</returns>
    /// <exception cref="InvalidOperationException">Thrown when currencies differ.</exception>
    /// <exception cref="OverflowException">Thrown when the sum exceeds the permitted range.</exception>
    public static Money Add(Money left, Money right)
    {
        ValidateSameCurrency(left, right);

        checked
        {
            var cents = (left.Amount * 100m) + (right.Amount * 100m);
            if (cents > MaximumCents)
            {
                throw new OverflowException("The monetary sum exceeds the permitted range.");
            }

            return new Money(cents / 100m, left.Currency);
        }
    }

    /// <summary>
    /// Subtracts a smaller monetary value from a larger value with identical currencies.
    /// </summary>
    /// <param name="left">The value to subtract from.</param>
    /// <param name="right">The value to subtract.</param>
    /// <returns>The exact nonnegative difference.</returns>
    /// <exception cref="InvalidOperationException">Thrown when currencies differ or the result would be negative.</exception>
    public static Money Subtract(Money left, Money right)
    {
        ValidateSameCurrency(left, right);

        if (right.Amount > left.Amount)
        {
            throw new InvalidOperationException("Money subtraction cannot produce a negative result.");
        }

        return new Money(left.Amount - right.Amount, left.Currency);
    }

    /// <summary>
    /// Compares this value with another monetary value of the same currency.
    /// </summary>
    /// <param name="other">The value to compare.</param>
    /// <returns>A negative, zero, or positive result based on amount ordering.</returns>
    /// <exception cref="InvalidOperationException">Thrown when currencies differ.</exception>
    public int CompareTo(Money? other)
    {
        if (other is null)
        {
            return 1;
        }

        ValidateSameCurrency(this, other);
        return Amount.CompareTo(other.Amount);
    }

    /// <summary>
    /// Returns the canonical two-decimal monetary text.
    /// </summary>
    /// <returns>The amount and currency in invariant-culture form.</returns>
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Amount:0.00} {Currency.Code}");
    }

    /// <summary>Adds two compatible monetary values.</summary>
    public static Money operator +(Money left, Money right) => Add(left, right);

    /// <summary>Subtracts a compatible nonnegative monetary value.</summary>
    public static Money operator -(Money left, Money right) => Subtract(left, right);

    /// <summary>Determines whether the left value is greater than the right value.</summary>
    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;

    /// <summary>Determines whether the left value is less than the right value.</summary>
    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;

    /// <summary>Determines whether the left value is greater than or equal to the right value.</summary>
    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;

    /// <summary>Determines whether the left value is less than or equal to the right value.</summary>
    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;

    private static void ValidateCurrency(CurrencyCode currency)
    {
        if (!string.Equals(currency.Code, "USD", StringComparison.Ordinal))
        {
            throw new ArgumentException("Only USD is currently supported.", nameof(currency));
        }
    }

    private static void ValidateSameCurrency(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException("Monetary operations require identical currencies.");
        }
    }
}
