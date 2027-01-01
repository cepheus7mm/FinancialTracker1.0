using System.Diagnostics;
using Microsoft.Win32;

namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Reads and observes the Windows application light/dark preference through the Personalize registry value and WPF-aware system notifications.
/// </summary>
public sealed class WindowsThemePreference : IWindowsThemePreference
{
    private const string PersonalizeRegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AppsUseLightThemeName = "AppsUseLightTheme";
    private bool disposed;

    /// <summary>
    /// Initializes the Windows preference adapter and subscribes to system preference-change notifications.
    /// </summary>
    public WindowsThemePreference()
    {
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    /// <inheritdoc />
    public event EventHandler? PreferenceChanged;

    /// <inheritdoc />
    public bool TryGetApplicationAppearance(out EffectiveAppearance appearance)
    {
        if (disposed)
        {
            appearance = EffectiveAppearance.Light;
            return false;
        }

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(PersonalizeRegistryPath);
            var value = key?.GetValue(AppsUseLightThemeName);
            if (value is int integerValue)
            {
                appearance = integerValue != 0 ? EffectiveAppearance.Light : EffectiveAppearance.Dark;
                return true;
            }

            Trace.TraceWarning("Windows application theme preference was unavailable; using Light.");
        }
        catch (Exception exception)
        {
            Trace.TraceWarning($"Could not read the Windows application theme preference: {exception.GetType().Name}. Using Light.");
        }

        appearance = EffectiveAppearance.Light;
        return false;
    }

    /// <summary>
    /// Raises the preference-change notification once and only for an active adapter.
    /// </summary>
    /// <param name="sender">The notification sender.</param>
    /// <param name="e">The user-preference-change arguments.</param>
    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (!disposed)
        {
            PreferenceChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
    }
}
