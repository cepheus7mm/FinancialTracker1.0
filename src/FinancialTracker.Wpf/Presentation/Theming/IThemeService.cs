namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Exposes selected theme mode and effective appearance and accepts runtime mode changes.
/// </summary>
public interface IThemeService : IDisposable
{
    /// <summary>
    /// Gets the appearance mode selected for the current session.
    /// </summary>
    AppearanceMode SelectedMode { get; }

    /// <summary>
    /// Gets the effective Light or Dark appearance currently applied.
    /// </summary>
    EffectiveAppearance EffectiveAppearance { get; }

    /// <summary>
    /// Raised when the selected mode changes.
    /// </summary>
    event EventHandler? SelectedModeChanged;

    /// <summary>
    /// Raised when the effective appearance changes.
    /// </summary>
    event EventHandler? EffectiveAppearanceChanged;

    /// <summary>
    /// Changes the selected mode and applies the resulting effective appearance.
    /// </summary>
    /// <param name="mode">The mode to select.</param>
    void ChangeMode(AppearanceMode mode);
}
