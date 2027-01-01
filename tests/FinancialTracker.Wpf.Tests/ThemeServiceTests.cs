using FinancialTracker.Wpf.Presentation.Theming;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies theme mode selection, effective appearance resolution, Windows notification handling, and disposal.
/// </summary>
[TestClass]
public sealed class ThemeServiceTests
{
    /// <summary>
    /// Verifies that a new theme service defaults to System and applies the Windows application preference.
    /// </summary>
    [TestMethod]
    public void NewServiceDefaultsToSystem()
    {
        var preference = new FakeWindowsThemePreference(EffectiveAppearance.Dark);
        var applier = new FakeThemeResourceApplier();

        using var service = new ThemeService(preference, applier);

        Assert.AreEqual(AppearanceMode.System, service.SelectedMode);
        Assert.AreEqual(EffectiveAppearance.Dark, service.EffectiveAppearance);
        Assert.AreEqual(EffectiveAppearance.Dark, applier.AppliedAppearance);
    }

    /// <summary>
    /// Verifies that explicit selections remain effective when Windows preference changes.
    /// </summary>
    [TestMethod]
    public void ExplicitModeIgnoresWindowsPreferenceChanges()
    {
        var preference = new FakeWindowsThemePreference(EffectiveAppearance.Light);
        var applier = new FakeThemeResourceApplier();
        using var service = new ThemeService(preference, applier);

        service.ChangeMode(AppearanceMode.Dark);
        preference.Appearance = EffectiveAppearance.Light;
        preference.RaisePreferenceChanged();

        Assert.AreEqual(AppearanceMode.Dark, service.SelectedMode);
        Assert.AreEqual(EffectiveAppearance.Dark, service.EffectiveAppearance);
    }

    /// <summary>
    /// Verifies that System mode follows preference changes while explicit mode changes are resolved immediately.
    /// </summary>
    [TestMethod]
    public void SystemModeFollowsPreferenceChanges()
    {
        var preference = new FakeWindowsThemePreference(EffectiveAppearance.Light);
        var applier = new FakeThemeResourceApplier();
        using var service = new ThemeService(preference, applier);

        service.ChangeMode(AppearanceMode.Dark);
        service.ChangeMode(AppearanceMode.System);
        preference.Appearance = EffectiveAppearance.Dark;
        preference.RaisePreferenceChanged();

        Assert.AreEqual(AppearanceMode.System, service.SelectedMode);
        Assert.AreEqual(EffectiveAppearance.Dark, service.EffectiveAppearance);
    }

    /// <summary>
    /// Verifies that preference read failure falls back to Light and remains usable.
    /// </summary>
    [TestMethod]
    public void PreferenceReadFailureUsesLightFallback()
    {
        var preference = new FakeWindowsThemePreference(EffectiveAppearance.Dark, false);
        var applier = new FakeThemeResourceApplier();

        using var service = new ThemeService(preference, applier);

        Assert.AreEqual(EffectiveAppearance.Light, service.EffectiveAppearance);
        Assert.AreEqual(EffectiveAppearance.Light, applier.AppliedAppearance);
    }

    /// <summary>
    /// Verifies that disposal unsubscribes and prevents later preference notifications from applying resources.
    /// </summary>
    [TestMethod]
    public void DisposeUnsubscribesPreferenceNotifications()
    {
        var preference = new FakeWindowsThemePreference(EffectiveAppearance.Light);
        var applier = new FakeThemeResourceApplier();
        var service = new ThemeService(preference, applier);

        service.Dispose();
        preference.Appearance = EffectiveAppearance.Dark;
        preference.RaisePreferenceChanged();

        Assert.IsTrue(preference.IsDisposed);
        Assert.AreEqual(0, preference.NotificationCount);
        Assert.ThrowsExactly<ObjectDisposedException>(() => service.ChangeMode(AppearanceMode.Dark));
    }

    private sealed class FakeThemeResourceApplier : IThemeResourceApplier
    {
        public EffectiveAppearance AppliedAppearance { get; private set; }

        public void Apply(EffectiveAppearance appearance)
        {
            AppliedAppearance = appearance;
        }
    }

    private sealed class FakeWindowsThemePreference : IWindowsThemePreference
    {
        private readonly bool readSucceeds;

        public FakeWindowsThemePreference(EffectiveAppearance appearance, bool readSucceeds = true)
        {
            Appearance = appearance;
            this.readSucceeds = readSucceeds;
        }

        public EffectiveAppearance Appearance { get; set; }

        public bool IsDisposed { get; private set; }

        public int NotificationCount { get; private set; }

        public event EventHandler? PreferenceChanged;

        public bool TryGetApplicationAppearance(out EffectiveAppearance appearance)
        {
            appearance = Appearance;
            return readSucceeds;
        }

        public void RaisePreferenceChanged()
        {
            if (!IsDisposed)
            {
                NotificationCount++;
                PreferenceChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Dispose()
        {
            IsDisposed = true;
        }
    }
}
