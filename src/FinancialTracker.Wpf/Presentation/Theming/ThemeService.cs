namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Owns the session-selected appearance mode, resolves System appearance, and applies it through the WPF resource adapter.
/// </summary>
public sealed class ThemeService : IThemeService
{
    private readonly object syncRoot = new();
    private readonly IWindowsThemePreference windowsPreference;
    private readonly IThemeResourceApplier resourceApplier;
    private bool disposed;

    /// <summary>
    /// Initializes the service to System mode, resolves the current Windows application preference, and subscribes to preference changes.
    /// </summary>
    /// <param name="windowsPreference">The Windows application-theme preference adapter.</param>
    /// <param name="resourceApplier">The WPF theme resource adapter.</param>
    public ThemeService(IWindowsThemePreference windowsPreference, IThemeResourceApplier resourceApplier)
    {
        this.windowsPreference = windowsPreference ?? throw new ArgumentNullException(nameof(windowsPreference));
        this.resourceApplier = resourceApplier ?? throw new ArgumentNullException(nameof(resourceApplier));

        windowsPreference.PreferenceChanged += OnWindowsPreferenceChanged;

        EffectiveAppearance = ResolveSystemAppearance();
        resourceApplier.Apply(EffectiveAppearance);
    }

    /// <inheritdoc />
    public AppearanceMode SelectedMode { get; private set; } = AppearanceMode.System;

    /// <inheritdoc />
    public EffectiveAppearance EffectiveAppearance { get; private set; }

    /// <inheritdoc />
    public event EventHandler? SelectedModeChanged;

    /// <inheritdoc />
    public event EventHandler? EffectiveAppearanceChanged;

    /// <inheritdoc />
    public void ChangeMode(AppearanceMode mode)
    {
        bool modeChanged;
        bool appearanceChanged;

        lock (syncRoot)
        {
            ThrowIfDisposed();

            modeChanged = SelectedMode != mode;
            var previousAppearance = EffectiveAppearance;
            SelectedMode = mode;
            EffectiveAppearance = ResolveEffectiveAppearance(mode);
            resourceApplier.Apply(EffectiveAppearance);
            appearanceChanged = previousAppearance != EffectiveAppearance;
        }

        if (modeChanged)
        {
            SelectedModeChanged?.Invoke(this, EventArgs.Empty);
        }

        if (appearanceChanged)
        {
            EffectiveAppearanceChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Handles Windows preference changes only while System mode is selected.
    /// </summary>
    /// <param name="sender">The preference-change sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnWindowsPreferenceChanged(object? sender, EventArgs e)
    {
        lock (syncRoot)
        {
            if (disposed || SelectedMode != AppearanceMode.System)
            {
                return;
            }

            var previousAppearance = EffectiveAppearance;
            EffectiveAppearance = ResolveSystemAppearance();
            resourceApplier.Apply(EffectiveAppearance);

            if (previousAppearance != EffectiveAppearance)
            {
                EffectiveAppearanceChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Resolves the effective appearance for the requested selected mode.
    /// </summary>
    /// <param name="mode">The selected appearance mode.</param>
    /// <returns>The Light or Dark appearance to apply.</returns>
    private EffectiveAppearance ResolveEffectiveAppearance(AppearanceMode mode)
    {
        return mode switch
        {
            AppearanceMode.Light => EffectiveAppearance.Light,
            AppearanceMode.Dark => EffectiveAppearance.Dark,
            AppearanceMode.System => ResolveSystemAppearance(),
            _ => ResolveSystemAppearance()
        };
    }

    /// <summary>
    /// Resolves System mode using the Windows adapter with a deterministic Light fallback.
    /// </summary>
    /// <returns>The resolved effective appearance.</returns>
    private EffectiveAppearance ResolveSystemAppearance()
    {
        return windowsPreference.TryGetApplicationAppearance(out var appearance)
            ? appearance
            : EffectiveAppearance.Light;
    }

    /// <summary>
    /// Throws when an operation is requested after service disposal.
    /// </summary>
    private void ThrowIfDisposed()
    {
        if (disposed)
        {
            throw new ObjectDisposedException(nameof(ThemeService));
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (syncRoot)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            windowsPreference.PreferenceChanged -= OnWindowsPreferenceChanged;
            windowsPreference.Dispose();
        }
    }
}
