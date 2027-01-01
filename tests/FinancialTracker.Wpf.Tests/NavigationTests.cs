using FinancialTracker.Wpf.Shell;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies the focused ViewModel-first navigation behavior in the presentation shell.
/// </summary>
[STATestClass]
public sealed class NavigationTests
{
    /// <summary>
    /// Verifies that Dashboard is the default selected destination and active placeholder.
    /// </summary>
    [TestMethod]
    public void DashboardIsSelectedByDefault()
    {
        var viewModel = new MainWindowViewModel();

        Assert.AreEqual("Dashboard", viewModel.SelectedDestination);
        Assert.AreEqual("Dashboard", viewModel.ActiveContent.Title);
        Assert.IsTrue(viewModel.NavigationDestinations[0].IsSelected);
        Assert.IsTrue(viewModel.NavigationDestinations.All(item => item.IsSelected == (item.Name == "Dashboard")));
    }

    /// <summary>
    /// Verifies that every approved destination can become the active placeholder.
    /// </summary>
    [TestMethod]
    public void EachApprovedDestinationCanBeSelected()
    {
        var viewModel = new MainWindowViewModel();

        foreach (var destination in viewModel.Destinations)
        {
            Assert.IsTrue(viewModel.SelectDestination(destination));
            Assert.AreEqual(destination, viewModel.SelectedDestination);
            Assert.AreEqual(destination, viewModel.ActiveContent.Title);
            Assert.IsTrue(viewModel.NavigationDestinations.Single(item => item.Name == destination).IsSelected);
        }
    }

    /// <summary>
    /// Verifies that the parameter-aware command selects destinations without clearing content.
    /// </summary>
    [TestMethod]
    public void SelectDestinationCommandUsesParameter()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.SelectDestinationCommand.Execute("Reports");

        Assert.AreEqual("Reports", viewModel.SelectedDestination);
        Assert.AreEqual("Reports", viewModel.ActiveContent.Title);
    }

    /// <summary>
    /// Verifies that repeated selection does not replace active content or selection state.
    /// </summary>
    [TestMethod]
    public void RepeatedSelectionIsHarmless()
    {
        var viewModel = new MainWindowViewModel();

        Assert.IsTrue(viewModel.SelectDestination("Accounts"));
        var activeContent = viewModel.ActiveContent;

        Assert.IsTrue(viewModel.SelectDestination("Accounts"));

        Assert.AreSame(activeContent, viewModel.ActiveContent);
        Assert.AreEqual("Accounts", viewModel.SelectedDestination);
    }

    /// <summary>
    /// Verifies that null, blank, and unknown destinations do not clear the active placeholder.
    /// </summary>
    [TestMethod]
    public void InvalidDestinationRequestsAreIgnored()
    {
        var viewModel = new MainWindowViewModel();
        Assert.IsTrue(viewModel.SelectDestination("Budgets"));
        var activeContent = viewModel.ActiveContent;

        Assert.IsFalse(viewModel.SelectDestination(null));
        Assert.IsFalse(viewModel.SelectDestination("  "));
        Assert.IsFalse(viewModel.SelectDestination("Unknown"));

        Assert.AreSame(activeContent, viewModel.ActiveContent);
        Assert.AreEqual("Budgets", viewModel.SelectedDestination);
    }

    /// <summary>
    /// Verifies active content and selected destination raise property notifications.
    /// </summary>
    [TestMethod]
    public void DestinationSelectionRaisesActiveContentNotifications()
    {
        var viewModel = new MainWindowViewModel();
        var activeContentNotifications = 0;
        var selectedDestinationNotifications = 0;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(MainWindowViewModel.ActiveContent))
            {
                activeContentNotifications++;
            }

            if (args.PropertyName == nameof(MainWindowViewModel.SelectedDestination))
            {
                selectedDestinationNotifications++;
            }
        };

        viewModel.SelectDestination("Settings");

        Assert.AreEqual(1, activeContentNotifications);
        Assert.AreEqual(1, selectedDestinationNotifications);
    }
}
