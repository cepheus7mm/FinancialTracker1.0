using FinancialTracker.Wpf;
using FinancialTracker.Wpf.Presentation.Settings;
using FinancialTracker.Wpf.Presentation.Theming;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies application settings defaults, validation, persistence, startup theme integration, and update serialization.
/// </summary>
[TestClass]
public sealed class ApplicationSettingsServiceTests
{
    private string temporaryDirectory = null!;

    /// <summary>
    /// Creates an isolated directory for the current filesystem test.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        temporaryDirectory = Path.Combine(Path.GetTempPath(), $"FinancialTrackerSettingsTests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(temporaryDirectory);
    }

    /// <summary>
    /// Removes only the current test's isolated directory.
    /// </summary>
    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(temporaryDirectory))
        {
            Directory.Delete(temporaryDirectory, recursive: true);
        }
    }

    /// <summary>
    /// Verifies first-run defaults do not create a settings file.
    /// </summary>
    [TestMethod]
    public async Task MissingSettingsFileReturnsDefaultsWithoutCreatingFile()
    {
        var settingsPath = GetSettingsPath();
        var service = new ApplicationSettingsService(settingsPath);

        var result = await service.LoadAsync();

        Assert.AreEqual(SettingsLoadStatus.Defaults, result.Status);
        Assert.AreEqual(AppearanceMode.System, result.Settings.AppearanceMode);
        Assert.AreEqual(ApplicationSettings.DefaultListZoomPercentage, result.Settings.GetListZoomPercentage("list-a"));
        Assert.IsFalse(File.Exists(settingsPath));
    }

    /// <summary>
    /// Verifies appearance and independent list zoom preferences survive a JSON round trip.
    /// </summary>
    [TestMethod]
    public async Task UpdatesPersistAndReloadIndependently()
    {
        var service = new ApplicationSettingsService(GetSettingsPath());
        await service.LoadAsync();
        await service.UpdateAppearanceModeAsync(AppearanceMode.Dark);
        await service.UpdateListZoomAsync(new ListZoomPreference("register", 130));
        await service.UpdateListZoomAsync(new ListZoomPreference("budget-list", 90));

        var loaded = await new ApplicationSettingsService(GetSettingsPath()).LoadAsync();

        Assert.AreEqual(SettingsLoadStatus.Loaded, loaded.Status);
        Assert.AreEqual(AppearanceMode.Dark, loaded.Settings.AppearanceMode);
        Assert.AreEqual(130, loaded.Settings.GetListZoomPercentage("register"));
        Assert.AreEqual(90, loaded.Settings.GetListZoomPercentage("budget-list"));
        Assert.AreEqual(ApplicationSettings.DefaultListZoomPercentage, loaded.Settings.GetListZoomPercentage("unconfigured-list"));
    }

    /// <summary>
    /// Verifies an omitted theme preference uses System while retaining saved list preferences.
    /// </summary>
    [TestMethod]
    public async Task MissingAppearanceModeDefaultsToSystem()
    {
        var settingsPath = GetSettingsPath();
        await File.WriteAllTextAsync(settingsPath, "{\"formatVersion\":1,\"listZoomPercentages\":{\"register\":120}}");

        var result = await new ApplicationSettingsService(settingsPath).LoadAsync();

        Assert.AreEqual(SettingsLoadStatus.Loaded, result.Status);
        Assert.AreEqual(AppearanceMode.System, result.Settings.AppearanceMode);
        Assert.AreEqual(120, result.Settings.GetListZoomPercentage("register"));
    }

    /// <summary>
    /// Verifies Light, Dark, and System appearance modes all survive persistence.
    /// </summary>
    [TestMethod]
    public async Task AllAppearanceModesRoundTrip()
    {
        var settingsPath = GetSettingsPath();
        var service = new ApplicationSettingsService(settingsPath);
        await service.LoadAsync();

        foreach (var mode in new[] { AppearanceMode.Light, AppearanceMode.Dark, AppearanceMode.System })
        {
            await service.UpdateAppearanceModeAsync(mode);
            var loaded = await new ApplicationSettingsService(settingsPath).LoadAsync();

            Assert.AreEqual(mode, loaded.Settings.AppearanceMode);
        }
    }

    /// <summary>
    /// Verifies that a persisted appearance mode is applied through the existing theme service contract.
    /// </summary>
    [TestMethod]
    public async Task LoadedAppearanceModeAppliesThroughThemeService()
    {
        var service = new ApplicationSettingsService(GetSettingsPath());
        await service.LoadAsync();
        await service.UpdateAppearanceModeAsync(AppearanceMode.Dark);
        var result = await new ApplicationSettingsService(GetSettingsPath()).LoadAsync();
        var resourceApplier = new TestThemeResourceApplier();

        using var themeService = new ThemeService(new TestWindowsThemePreference(EffectiveAppearance.Light), resourceApplier);
        themeService.ChangeMode(result.Settings.AppearanceMode);

        Assert.AreEqual(AppearanceMode.Dark, themeService.SelectedMode);
        Assert.AreEqual(EffectiveAppearance.Dark, resourceApplier.AppliedAppearance);
    }

    /// <summary>
    /// Verifies malformed, unsupported, or invalid preference files report failure without changing the source file.
    /// </summary>
    [TestMethod]
    public async Task InvalidSettingsAreReportedAndPreserved()
    {
        string[] invalidDocuments =
        [
            "{ malformed",
            "{\"formatVersion\":2,\"appearanceMode\":\"Dark\",\"listZoomPercentages\":{}}",
            "{\"formatVersion\":1,\"appearanceMode\":\"Unknown\",\"listZoomPercentages\":{}}",
            "{\"formatVersion\":1,\"appearanceMode\":\"Dark\",\"listZoomPercentages\":{\"register\":95}}",
            "{\"formatVersion\":1,\"appearanceMode\":\"Dark\",\"listZoomPercentages\":{\"register\":210}}",
            "{\"formatVersion\":1,\"appearanceMode\":\"Dark\",\"listZoomPercentages\":{\"\":100}}",
        ];

        foreach (var invalidDocument in invalidDocuments)
        {
            var settingsPath = GetSettingsPath();
            await File.WriteAllTextAsync(settingsPath, invalidDocument);
            var result = await new ApplicationSettingsService(settingsPath).LoadAsync();

            Assert.AreEqual(SettingsLoadStatus.Failed, result.Status);
            Assert.IsNotNull(result.Error);
            Assert.AreEqual(AppearanceMode.System, result.Settings.AppearanceMode);
            Assert.AreEqual(invalidDocument, await File.ReadAllTextAsync(settingsPath));
            File.Delete(settingsPath);
        }
    }

    /// <summary>
    /// Verifies a settings path that cannot be read is explicitly reported instead of treated as first run.
    /// </summary>
    [TestMethod]
    public async Task ReadFailureIsObservable()
    {
        var settingsPath = GetSettingsPath();
        Directory.CreateDirectory(settingsPath);

        var result = await new ApplicationSettingsService(settingsPath).LoadAsync();

        Assert.AreEqual(SettingsLoadStatus.Failed, result.Status);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(Directory.Exists(settingsPath));
    }

    /// <summary>
    /// Verifies failed writes surface an error and do not publish an unpersisted settings snapshot.
    /// </summary>
    [TestMethod]
    public async Task WriteFailureIsObservableAndDoesNotPublishUpdate()
    {
        var blockingFile = Path.Combine(temporaryDirectory, "not-a-directory");
        await File.WriteAllTextAsync(blockingFile, "occupied");
        var service = new ApplicationSettingsService(Path.Combine(blockingFile, "settings.json"));
        await service.LoadAsync();

        await Assert.ThrowsExactlyAsync<IOException>(() => service.UpdateAppearanceModeAsync(AppearanceMode.Dark));

        var snapshot = await service.GetSnapshotAsync();
        Assert.AreEqual(AppearanceMode.System, snapshot.AppearanceMode);
    }

    /// <summary>
    /// Verifies simultaneous updates preserve unrelated preferences through serialized writes.
    /// </summary>
    [TestMethod]
    public async Task ConcurrentUpdatesRetainUnrelatedPreferences()
    {
        var service = new ApplicationSettingsService(GetSettingsPath());
        await service.LoadAsync();

        await Task.WhenAll(
            service.UpdateAppearanceModeAsync(AppearanceMode.Dark),
            service.UpdateListZoomAsync(new ListZoomPreference("register", 160)));

        var loaded = await new ApplicationSettingsService(GetSettingsPath()).LoadAsync();

        Assert.AreEqual(AppearanceMode.Dark, loaded.Settings.AppearanceMode);
        Assert.AreEqual(160, loaded.Settings.GetListZoomPercentage("register"));
    }

    /// <summary>
    /// Verifies the application composition root provides one application-scoped settings service.
    /// </summary>
    [TestMethod]
    public void SettingsServiceIsRegisteredAsSingleton()
    {
        var services = new ServiceCollection();
        services.AddFinancialTrackerWpf();
        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<IApplicationSettingsService>();
        var second = provider.GetRequiredService<IApplicationSettingsService>();

        Assert.AreSame(first, second);
    }

    private string GetSettingsPath()
    {
        return Path.Combine(temporaryDirectory, "settings.json");
    }

    private sealed class TestThemeResourceApplier : IThemeResourceApplier
    {
        public EffectiveAppearance AppliedAppearance { get; private set; }

        public void Apply(EffectiveAppearance appearance)
        {
            AppliedAppearance = appearance;
        }
    }

    private sealed class TestWindowsThemePreference : IWindowsThemePreference
    {
        public TestWindowsThemePreference(EffectiveAppearance appearance)
        {
            Appearance = appearance;
        }

        public EffectiveAppearance Appearance { get; }

        public event EventHandler? PreferenceChanged
        {
            add { }
            remove { }
        }

        public bool TryGetApplicationAppearance(out EffectiveAppearance appearance)
        {
            appearance = Appearance;
            return true;
        }

        public void Dispose()
        {
        }
    }
}
