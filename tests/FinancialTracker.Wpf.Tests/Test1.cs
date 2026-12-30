using FinancialTracker.Wpf;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies the WPF startup composition and test infrastructure.
/// </summary>
[STATestClass]
public sealed class WpfInfrastructureTests
{
    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Verifies that the MSTest infrastructure identifies the current test.
    /// </summary>
    [TestMethod]
    public void MSTestInfrastructureRuns()
    {
        Assert.AreEqual(nameof(MSTestInfrastructureRuns), TestContext.TestName);
    }

    /// <summary>
    /// Verifies that the composition root registers the main window as transient.
    /// </summary>
    [TestMethod]
    public void MainWindowIsRegisteredAsTransient()
    {
        var services = new ServiceCollection();
        services.AddFinancialTrackerWpf();

        var descriptor = services.Single(descriptor => descriptor.ServiceType == typeof(MainWindow));

        Assert.AreEqual(ServiceLifetime.Transient, descriptor.Lifetime);
    }

    /// <summary>
    /// Verifies that the composition root can construct the initial window.
    /// </summary>
    [TestMethod]
    public void MainWindowCanBeResolved()
    {
        var services = new ServiceCollection();
        services.AddFinancialTrackerWpf();

        using var provider = services.BuildServiceProvider();
        var window = provider.GetRequiredService<MainWindow>();

        Assert.AreEqual("Financial Tracker 1.0", window.Title);
    }

    /// <summary>
    /// Verifies registered services pass build-time scope and dependency validation.
    /// </summary>
    [TestMethod]
    public void RegistrationsPassProviderValidation()
    {
        var services = new ServiceCollection();
        services.AddFinancialTrackerWpf();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true,
        });

        Assert.IsNotNull(provider.GetRequiredService<MainWindow>());
    }
}
