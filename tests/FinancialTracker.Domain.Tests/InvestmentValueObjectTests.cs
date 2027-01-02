using FinancialTracker.Domain;

namespace FinancialTracker.Domain.Tests;

[TestClass]
public sealed class SecurityQuantityTests
{
    [TestMethod]
    [DataRow("0")]
    [DataRow("1")]
    [DataRow("0.00000001")]
    [DataRow("123.456789")]
    [DataRow("123.45678900")]
    public void ConstructorAcceptsNonnegativeEightPlaceValues(string value)
    {
        var quantity = new SecurityQuantity(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture));

        Assert.AreEqual(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture), quantity.Quantity);
        Assert.IsTrue(quantity.Quantity >= 0m);
    }

    [TestMethod]
    [DataRow("-0.00000001")]
    [DataRow("-1")]
    [DataRow("0.000000001")]
    [DataRow("1.123456789")]
    public void ConstructorRejectsNegativeOrOverScaleValues(string value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SecurityQuantity(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [TestMethod]
    public void EqualityAndCanonicalTextUseExactDecimalValue()
    {
        var quantity = new SecurityQuantity(123.45000000m);

        Assert.AreEqual(quantity, new SecurityQuantity(123.45m));
        Assert.AreEqual("123.45", quantity.ToString());
        Assert.AreEqual("100", new SecurityQuantity(100m).ToString());
        Assert.AreEqual("0", new SecurityQuantity(0m).ToString());
    }

    [TestMethod]
    public void TryCreateAndComparisonUseValidatedValues()
    {
        Assert.IsTrue(SecurityQuantity.TryCreate(1.25m, out var quantity));
        Assert.IsNotNull(quantity);
        Assert.IsFalse(SecurityQuantity.TryCreate(-1m, out var rejected));
        Assert.IsNull(rejected);

        Assert.IsTrue(new SecurityQuantity(1m).CompareTo(new SecurityQuantity(2m)) < 0);
        Assert.IsTrue(new SecurityQuantity(2m).CompareTo(new SecurityQuantity(1m)) > 0);
    }
}

[TestClass]
public sealed class UnitPriceTests
{
    [TestMethod]
    [DataRow("0")]
    [DataRow("10.005")]
    [DataRow("98.50000000")]
    [DataRow("123456789.12345678")]
    public void ConstructorAcceptsNonnegativeEightPlaceValues(string value)
    {
        var price = new UnitPrice(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture));

        Assert.AreEqual(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture), price.Price);
        Assert.IsTrue(price.Price >= 0m);
    }

    [TestMethod]
    [DataRow("-0.01")]
    [DataRow("-1")]
    [DataRow("10.005000001")]
    [DataRow("1.123456789")]
    public void ConstructorRejectsNegativeOrOverScaleValues(string value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new UnitPrice(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [TestMethod]
    public void EqualityAndCanonicalTextUseExactDecimalValue()
    {
        var price = new UnitPrice(10.00500000m);

        Assert.AreEqual(price, new UnitPrice(10.005m));
        Assert.AreEqual("10.005", price.ToString());
        Assert.AreEqual("100", new UnitPrice(100m).ToString());
        Assert.AreEqual("0", new UnitPrice(0m).ToString());
    }

    [TestMethod]
    public void TryCreateAndComparisonUseValidatedValues()
    {
        Assert.IsTrue(UnitPrice.TryCreate(98.50m, out var price));
        Assert.IsNotNull(price);
        Assert.IsFalse(UnitPrice.TryCreate(-1m, out var rejected));
        Assert.IsNull(rejected);

        Assert.IsTrue(new UnitPrice(98.5m).CompareTo(new UnitPrice(98.51m)) < 0);
        Assert.IsTrue(new UnitPrice(98.51m).CompareTo(new UnitPrice(98.5m)) > 0);
    }
}
