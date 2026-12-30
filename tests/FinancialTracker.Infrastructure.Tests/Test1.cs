namespace FinancialTracker.Infrastructure.Tests;

[TestClass]
public sealed class InfrastructureVerificationTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public void MSTestInfrastructureRuns()
    {
        Assert.AreEqual(nameof(MSTestInfrastructureRuns), TestContext.TestName);
    }
}
