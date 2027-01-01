using System.Windows.Controls;
using System.Windows;
using FinancialTracker.Wpf.Presentation.Behaviors;
using FinancialTracker.Wpf.Presentation.Settings;
using FinancialTracker.Wpf.Presentation.Theming;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies list zoom range, notch accumulation, independence, persistence boundaries, and DPI configuration.
/// </summary>
[STATestClass]
public sealed class ListZoomBehaviorTests
{
    /// <summary>
    /// Verifies default and reset values plus every supported boundary and step.
    /// </summary>
    [TestMethod]
    public void ZoomStateCoversDefaultsStepsAndBounds()
    {
        var state = new ListZoomState();
        Assert.AreEqual(100, state.Percentage);

        state.Move(-13);
        Assert.AreEqual(70, state.Percentage);
        state.Move(13);
        Assert.AreEqual(200, state.Percentage);
        state.Reset();
        Assert.AreEqual(100, state.Percentage);

        for (var percentage = 70; percentage <= 200; percentage += 10)
        {
            Assert.AreEqual(percentage, state.Set(percentage));
        }
    }

    /// <summary>
    /// Verifies invalid state percentages are rejected by the settings contract.
    /// </summary>
    [TestMethod]
    public void ZoomStateRejectsInvalidPercentages()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ListZoomState(95));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ListZoomState(210));
    }

    /// <summary>
    /// Verifies mouse-wheel partial deltas accumulate without losing or duplicating notches.
    /// </summary>
    [TestMethod]
    public void WheelAccumulatorPreservesPartialNotches()
    {
        var accumulator = new ListZoomWheelAccumulator();

        Assert.AreEqual(0, accumulator.Add(60));
        Assert.AreEqual(1, accumulator.Add(60));
        Assert.AreEqual(1, accumulator.Add(120));
        Assert.AreEqual(-1, accumulator.Add(-120));

        Assert.AreEqual(2, accumulator.Add(240));
        Assert.AreEqual(-2, accumulator.Add(-240));
    }

    /// <summary>
    /// Verifies behavior attachment loads independently and applies DataGrid typography and dimensions.
    /// </summary>
    [TestMethod]
    public void BehaviorAppliesIndependentSavedPercentageToListLayout()
    {
        var service = new TestSettingsService(130);
        var grid = new DataGrid
        {
            RowHeight = 22,
            ColumnHeaderHeight = 32,
            FontSize = 12,
        };

        var behavior = ListZoomBehavior.Attach(grid, new ListZoomBehaviorOptions("register", service));

        SpinUntil(() => behavior.Percentage == 130);
        Assert.AreEqual(130, behavior.Percentage);
        Assert.AreEqual(15.6, grid.FontSize, 0.001);
        Assert.AreEqual(28.6, grid.RowHeight, 0.001);
        Assert.AreEqual(41.6, grid.ColumnHeaderHeight, 0.001);

        behavior.Detach();
        Assert.AreEqual(0, service.UpdateCount);
    }

    /// <summary>
    /// Verifies a newer interaction wins over a delayed initial settings load.
    /// </summary>
    [TestMethod]
    public async Task InteractionWinsOverDelayedLoad()
    {
        var loadGate = new TaskCompletionSource<SettingsLoadResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new TestSettingsService(130, loadGate);
        var box = new ListBox();
        var behavior = ListZoomBehavior.Attach(box, new ListZoomBehaviorOptions("test-list", service));

        await Task.Delay(10);
        Assert.AreEqual(100, behavior.Reset());
        loadGate.TrySetResult(new SettingsLoadResult(
            SettingsLoadStatus.Loaded,
            new ApplicationSettings(AppearanceMode.System, new Dictionary<string, int> { ["test-list"] = 130 })));
        await Task.Delay(20);

        Assert.AreEqual(100, behavior.Percentage);
        behavior.Detach();
    }

    /// <summary>
    /// Verifies a save failure is reported instead of being hidden.
    /// </summary>
    [TestMethod]
    public async Task SaveFailureIsReported()
    {
        var service = new TestSettingsService(100) { ThrowOnUpdate = true };
        var feedback = new TestListZoomFeedback();
        var grid = new DataGrid();
        var behavior = ListZoomBehavior.Attach(grid, new ListZoomBehaviorOptions("test-list", service, feedback));
        await Task.Delay(10);

        behavior.Reset();
        await Task.Delay(30);

        Assert.IsTrue(feedback.FailureCount > 0);
        Assert.IsTrue(service.UpdateCount > 0);
        behavior.Detach();
    }

    /// <summary>
    /// Verifies detach removes behavior lifetime and does not permit stale updates.
    /// </summary>
    [TestMethod]
    public void DetachIsRepeatableAndPreventsDuplicateAttachment()
    {
        var service = new TestSettingsService(100);
        var box = new ListBox();

        var first = ListZoomBehavior.Attach(box, new ListZoomBehaviorOptions("test-list", service));
        var second = ListZoomBehavior.Attach(box, new ListZoomBehaviorOptions("test-list", service));

        Assert.AreSame(first, second);
        first.Detach();
        first.Detach();

        var reattached = ListZoomBehavior.Attach(box, new ListZoomBehaviorOptions("test-list", service));
        Assert.AreNotSame(first, reattached);
        reattached.Detach();
    }

    /// <summary>
    /// Verifies PerMonitorV2 is configured in the WPF project manifest.
    /// </summary>
    [TestMethod]
    public void WpfProjectDeclaresPerMonitorV2Manifest()
    {
        var repositoryRoot = FindRepositoryRoot(AppContext.BaseDirectory);
        var csproj = File.ReadAllText(Path.Combine(repositoryRoot, "src", "FinancialTracker.Wpf", "FinancialTracker.Wpf.csproj"));
        var manifest = File.ReadAllText(Path.Combine(repositoryRoot, "src", "FinancialTracker.Wpf", "app.manifest"));

        StringAssert.Contains(csproj, "app.manifest");
        StringAssert.Contains(manifest, "PerMonitorV2");
        StringAssert.Contains(manifest, "true/pm");
    }

    private static void SpinUntil(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(2);
        while (!condition() && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(10);
        }
    }

    private static string FindRepositoryRoot(string startPath)
    {
        var directory = new DirectoryInfo(startPath);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "FinancialTracker.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    private sealed class TestSettingsService : IApplicationSettingsService
    {
        private readonly TaskCompletionSource<SettingsLoadResult>? loadGate;
        private readonly ApplicationSettings settings;

        public TestSettingsService(int percentage, TaskCompletionSource<SettingsLoadResult>? loadGate = null)
        {
            this.loadGate = loadGate;
            settings = new ApplicationSettings(AppearanceMode.System, new Dictionary<string, int>
            {
                ["register"] = percentage,
            });
        }

        public int UpdateCount { get; private set; }
        public bool ThrowOnUpdate { get; set; }

        public async Task<SettingsLoadResult> LoadAsync(CancellationToken cancellationToken = default)
        {
            if (loadGate is not null)
            {
                return await loadGate.Task.WaitAsync(cancellationToken);
            }

            return await Task.FromResult(new SettingsLoadResult(SettingsLoadStatus.Loaded, settings));
        }

        public Task<ApplicationSettings> GetSnapshotAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(settings);
        }

        public Task UpdateAppearanceModeAsync(AppearanceMode appearanceMode, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task UpdateListZoomAsync(ListZoomPreference preference, CancellationToken cancellationToken = default)
        {
            UpdateCount++;
            if (ThrowOnUpdate)
            {
                throw new IOException("Simulated settings write failure.");
            }

            return Task.CompletedTask;
        }
    }

    private sealed class TestListZoomFeedback : IListZoomFeedback
    {
        public int FailureCount { get; private set; }

        public void ReportFailure(string operation, Exception exception)
        {
            FailureCount++;
        }
    }
}
