using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FinancialTracker.Domain;

/// <summary>
/// Represents an immutable signed account position in an exact decimal currency.
/// It does not infer account classification or calculate net worth.
/// </summary>
public sealed record AccountBalance
{
    private const decimal MinimumCents = -9_223_372_036_854_775_808m;
    private const decimal MaximumCents = 9_223_372_036_854_775_807m;

    /// <summary>
    /// Initializes a validated signed account position.
    /// </summary>
    /// <param name="amount">The signed amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the position.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for fractional-cent or out-of-range amounts.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="currency"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="currency"/> is unsupported.</exception>
    public AccountBalance(decimal amount, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        if (!string.Equals(currency.Code, "USD", StringComparison.Ordinal))
        {
            throw new ArgumentException("Only USD is currently supported.", nameof(currency));
        }

        decimal cents;
        try
        {
            cents = amount * 100m;
        }
        catch (OverflowException)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount exceeds the permitted balance range.");
        }

        if (cents != decimal.Truncate(cents))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "AccountBalance cannot contain fractional cents.");
        }

        if (cents < MinimumCents || cents > MaximumCents)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount exceeds the permitted balance range.");
        }

        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Gets the exact signed account position.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency identity of the position.
    /// </summary>
    public CurrencyCode Currency { get; }

    /// <summary>
    /// Creates a validated signed account position.
    /// </summary>
    /// <param name="amount">The signed amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the position.</param>
    /// <returns>The validated balance value.</returns>
    public static AccountBalance Create(decimal amount, CurrencyCode currency)
    {
        return new AccountBalance(amount, currency);
    }

    /// <summary>
    /// Attempts to create a validated signed account position.
    /// </summary>
    /// <param name="amount">The signed amount with no more than two decimal places.</param>
    /// <param name="currency">The supported currency of the position.</param>
    /// <param name="balance">The validated value, or null when validation fails.</param>
    /// <returns><see langword="true"/> when the value is valid; otherwise <see langword="false"/>.</returns>
    public static bool TryCreate(decimal amount, CurrencyCode? currency, [NotNullWhen(true)] out AccountBalance? balance)
    {
        try
        {
            balance = new AccountBalance(amount, currency!);
            return true;
        }
        catch (ArgumentException)
        {
            balance = null;
            return false;
        }
        catch (OverflowException)
        {
            balance = null;
            return false;
        }
    }

    /// <summary>
    /// Adds an exact monetary increase to this signed position.
    /// </summary>
    /// <param name="amount">The monetary increase.</param>
    /// <returns>The new signed position.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="amount"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when currencies differ.</exception>
    /// <exception cref="OverflowException">Thrown when the result exceeds the signed balance range.</exception>
    public AccountBalance Increase(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        ValidateSameCurrency(amount);

        decimal cents;
        try
        {
            cents = checked((Amount * 100m) + (amount.Amount * 100m));
        }
        catch (OverflowException exception)
        {
            throw new OverflowException("The account balance result exceeds the permitted range.", exception);
        }

        if (cents < MinimumCents || cents > MaximumCents)
        {
            throw new OverflowException("The account balance result exceeds the permitted range.");
        }

        return new AccountBalance(cents / 100m, Currency);
    }

    /// <summary>
    /// Subtracts an exact monetary decrease from this signed position.
    /// </summary>
    /// <param name="amount">The monetary decrease.</param>
    /// <returns>The new signed position.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="amount"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when currencies differ.</exception>
    /// <exception cref="OverflowException">Thrown when the result exceeds the signed balance range.</exception>
    public AccountBalance Decrease(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        ValidateSameCurrency(amount);

        decimal cents;
        try
        {
            cents = checked((Amount * 100m) - (amount.Amount * 100m));
        }
        catch (OverflowException exception)
        {
            throw new OverflowException("The account balance result exceeds the permitted range.", exception);
        }

        if (cents < MinimumCents || cents > MaximumCents)
        {
            throw new OverflowException("The account balance result exceeds the permitted range.");
        }

        return new AccountBalance(cents / 100m, Currency);
    }

    /// <summary>
    /// Returns the canonical two-decimal balance text.
    /// </summary>
    /// <returns>The signed amount and currency in invariant-culture form.</returns>
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Amount:0.00} {Currency.Code}");
    }

    /// <summary>Adds a compatible monetary increase to the balance.</summary>
    public static AccountBalance operator +(AccountBalance balance, Money amount) => balance.Increase(amount);

    /// <summary>Subtracts a compatible monetary decrease from the balance.</summary>
    public static AccountBalance operator -(AccountBalance balance, Money amount) => balance.Decrease(amount);

    private void ValidateSameCurrency(Money amount)
    {
        if (Currency != amount.Currency)
        {
            throw new InvalidOperationException("Balance arithmetic requires identical currencies.");
        }
    }
}
