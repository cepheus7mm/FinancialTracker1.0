namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Provides the Windows application-theme preference and reports preference changes.
/// </summary>
public interface IWindowsThemePreference : IDisposable
{
    /// <summary>
    /// Raised when the Windows theme preference may have changed.
    /// </summary>
    event EventHandler? PreferenceChanged;

    /// <summary>
    /// Reads the Windows application light/dark preference.
    /// </summary>
    /// <param name="appearance">Receives Light or Dark when the preference is read successfully.</param>
    /// <returns><see langword="true"/> when read successfully; otherwise <see langword="false"/>.</returns>
    bool TryGetApplicationAppearance(out EffectiveAppearance appearance);
}
