using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using FinancialTracker.Wpf.Shell;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies the MainWindow presentation shell composition and placeholder state.
/// </summary>
[STATestClass]
public sealed class MainWindowShellTests
{
    /// <summary>
    /// Verifies that the window exposes navigation, active-content, and status regions.
    /// </summary>
    [TestMethod]
    public void MainWindowContainsThreeShellRegions()
    {
        var window = new MainWindow();

        Assert.IsNotNull(window.FindName("ShellNavigationRegion"));
        Assert.IsNotNull(window.FindName("ActiveContentRegion"));
        Assert.IsNotNull(window.FindName("StatusBarRegion"));
        Assert.AreEqual("Financial Tracker 1.0", window.Title);
    }

    /// <summary>
    /// Verifies that destinations are displayed as noninteractive placeholder text.
    /// </summary>
    [TestMethod]
    public void DestinationListContainsApprovedPlaceholders()
    {
        var window = new MainWindow();
        var destinations = Assert.IsInstanceOfType<ItemsControl>(window.FindName("DestinationList"));
        var viewModel = Assert.IsInstanceOfType<MainWindowViewModel>(window.DataContext);

        CollectionAssert.AreEqual(
            new[] { "Dashboard", "Accounts", "Transactions", "Budgets", "Investments", "Reconciliation", "Reports", "Settings" },
            viewModel.Destinations.ToArray());
        Assert.AreSame(viewModel.Destinations, destinations.ItemsSource);
    }

    /// <summary>
    /// Verifies that neutral placeholder content and status are bound to the shell view model.
    /// </summary>
    [TestMethod]
    public void PlaceholderContentAndStatusUseShellViewModel()
    {
        var window = new MainWindow();
        var viewModel = Assert.IsInstanceOfType<MainWindowViewModel>(window.DataContext);

        Assert.AreEqual("Application Content", viewModel.ActiveContentTitle);
        Assert.AreEqual("The active content area is ready for future presentation features.", viewModel.ActiveContentMessage);
        Assert.AreEqual("Ready", viewModel.StatusText);

        var title = Assert.IsInstanceOfType<TextBlock>(window.FindName("ActiveContentTitleTextBlock"));
        var status = Assert.IsInstanceOfType<TextBlock>(window.FindName("StatusTextBlock"));

        Assert.AreEqual(viewModel.ActiveContentTitle, title.Text);
        Assert.AreEqual(viewModel.StatusText, status.Text);
    }

    /// <summary>
    /// Verifies that shell composition uses shared dictionary keys instead of local theme colors.
    /// </summary>
    [TestMethod]
    public void ShellUsesSharedDynamicResources()
    {
        var xaml = ReadMainWindowXaml();

        StringAssert.Contains(xaml, "{DynamicResource SurfaceBrush}");
        StringAssert.Contains(xaml, "{DynamicResource BorderBrush}");
        StringAssert.Contains(xaml, "{DynamicResource SpacingMedium}");
        StringAssert.Contains(xaml, "{DynamicResource HeadingTextStyle}");
        Assert.IsFalse(xaml.Contains("#FF", StringComparison.OrdinalIgnoreCase));
    }

    private static string ReadMainWindowXaml()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "FinancialTracker.Wpf", "MainWindow.xaml");
            if (File.Exists(candidate))
            {
                return File.ReadAllText(candidate);
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate MainWindow.xaml.");
    }
}
