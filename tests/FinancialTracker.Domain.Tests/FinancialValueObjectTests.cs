using FinancialTracker.Domain;

namespace FinancialTracker.Domain.Tests;

[TestClass]
public sealed class CurrencyCodeTests
{
    [TestMethod]
    public void Create_NormalizesSupportedCode()
    {
        var code = new CurrencyCode("usd");

        Assert.AreEqual("USD", code.Code);
        Assert.AreEqual("USD", code.ToString());
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("US")]
    [DataRow("USDD")]
    [DataRow("US1")]
    [DataRow(" EUR")]
    [DataRow("EUR")]
    public void CreateRejectsMalformedOrUnsupportedCode(string? code)
    {
        Assert.Throws<ArgumentException>(() => new CurrencyCode(code!));
    }

    [TestMethod]
    public void EqualityUsesNormalizedCurrencyIdentity()
    {
        Assert.AreEqual(new CurrencyCode("USD"), new CurrencyCode("usd"));
    }

    [TestMethod]
    public void TryCreateReturnsFalseForInvalidCode()
    {
        Assert.IsFalse(CurrencyCode.TryCreate("EUR", out var code));
        Assert.IsNull(code);
    }
}

[TestClass]
public sealed class MoneyTests
{
    [TestMethod]
    public void ConstructorPreservesExactAmountAndCurrency()
    {
        var currency = new CurrencyCode("USD");

        var money = new Money(123.45m, currency);

        Assert.AreEqual(123.45m, money.Amount);
        Assert.AreEqual(currency, money.Currency);
        Assert.AreEqual("123.45 USD", money.ToString());
    }

    [TestMethod]
    [DataRow(-0.01)]
    [DataRow(0.001)]
    [DataRow(1.001)]
    public void ConstructorRejectsNegativeOrFractionalCentAmount(double amount)
    {
        var currency = new CurrencyCode("USD");

        Assert.Throws<ArgumentOutOfRangeException>(() => new Money((decimal)amount, currency));
    }

    [TestMethod]
    public void ConstructorRejectsOverflow()
    {
        var currency = new CurrencyCode("USD");

        Assert.Throws<ArgumentOutOfRangeException>(() => new Money(92_233_720_368_547_758.08m, currency));
    }

    [TestMethod]
    public void ConstructorAcceptsMaximumCents()
    {
        var currency = new CurrencyCode("USD");

        var money = new Money(92_233_720_368_547_758.07m, currency);

        Assert.AreEqual(92_233_720_368_547_758.07m, money.Amount);
    }

    [TestMethod]
    public void EqualityIncludesAmountAndCurrency()
    {
        var money = new Money(10m, new CurrencyCode("USD"));

        Assert.AreEqual(money, new Money(10.00m, new CurrencyCode("usd")));
        Assert.AreNotEqual(money, new Money(10.01m, new CurrencyCode("USD")));
    }

    [TestMethod]
    public void AdditionAndSubtractionPreserveExactValues()
    {
        var currency = new CurrencyCode("USD");
        var left = new Money(10.25m, currency);
        var right = new Money(3.10m, currency);

        Assert.AreEqual(new Money(13.35m, currency), left + right);
        Assert.AreEqual(new Money(7.15m, currency), left - right);
    }

    [TestMethod]
    public void SubtractionRejectsNegativeResult()
    {
        var currency = new CurrencyCode("USD");

        Assert.Throws<InvalidOperationException>(
            () => new Money(1m, currency) - new Money(1.01m, currency));
    }

    [TestMethod]
    public void AdditionRejectsOverflow()
    {
        var currency = new CurrencyCode("USD");
        var maximum = new Money(92_233_720_368_547_758.07m, currency);

        Assert.Throws<OverflowException>(() => maximum + new Money(0.01m, currency));
    }
}

[TestClass]
public sealed class AccountBalanceTests
{
    [TestMethod]
    [DataRow(-125.50)]
    [DataRow(0)]
    [DataRow(125.50)]
    public void ConstructorAcceptsSignedPositions(double amount)
    {
        var balance = new AccountBalance((decimal)amount, new CurrencyCode("USD"));

        Assert.AreEqual((decimal)amount, balance.Amount);
    }

    [TestMethod]
    [DataRow(0.001)]
    [DataRow(-0.001)]
    public void ConstructorRejectsFractionalCents(double amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccountBalance((decimal)amount, new CurrencyCode("USD")));
    }

    [TestMethod]
    public void ConstructorAcceptsSignedCentBoundaries()
    {
        var currency = new CurrencyCode("USD");

        var minimum = new AccountBalance(-92_233_720_368_547_758.08m, currency);
        var maximum = new AccountBalance(92_233_720_368_547_758.07m, currency);

        Assert.AreEqual(-92_233_720_368_547_758.08m, minimum.Amount);
        Assert.AreEqual(92_233_720_368_547_758.07m, maximum.Amount);
    }

    [TestMethod]
    public void ConstructorRejectsValuesOutsideCentBoundaries()
    {
        var currency = new CurrencyCode("USD");

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccountBalance(-92_233_720_368_547_758.09m, currency));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccountBalance(92_233_720_368_547_758.08m, currency));
    }

    [TestMethod]
    public void IncreaseAndDecreaseCrossZeroExactly()
    {
        var balance = new AccountBalance(-10m, new CurrencyCode("USD"));
        var money = new Money(15m, new CurrencyCode("USD"));

        Assert.AreEqual(5m, (balance.Increase(money)).Amount);
        Assert.AreEqual(-25m, (balance.Decrease(money)).Amount);
    }

    [TestMethod]
    public void ArithmeticRejectsOverflow()
    {
        var currency = new CurrencyCode("USD");
        var maximum = new AccountBalance(92_233_720_368_547_758.07m, currency);

        Assert.Throws<OverflowException>(() => maximum.Increase(new Money(0.01m, currency)));
    }

    [TestMethod]
    public void EqualityIncludesSignedAmountAndCurrency()
    {
        var first = new AccountBalance(-10m, new CurrencyCode("USD"));

        Assert.AreEqual(first, new AccountBalance(-10.00m, new CurrencyCode("usd")));
        Assert.AreNotEqual(first, new AccountBalance(10m, new CurrencyCode("USD")));
    }
}
