namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Identifies the appearance mode selected by the user.
/// </summary>
public enum AppearanceMode
{
    /// <summary>
    /// Uses the light appearance regardless of the Windows application preference.
    /// </summary>
    Light,

    /// <summary>
    /// Uses the dark appearance regardless of the Windows application preference.
    /// </summary>
    Dark,

    /// <summary>
    /// Resolves the effective appearance from the Windows application preference.
    /// </summary>
    System
}
