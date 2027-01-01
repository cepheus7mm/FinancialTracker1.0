namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Applies an effective appearance to the WPF application resource dictionaries.
/// </summary>
public interface IThemeResourceApplier
{
    /// <summary>
    /// Replaces the dedicated theme dictionary with the dictionary for the effective appearance.
    /// </summary>
    /// <param name="appearance">The effective appearance to apply.</param>
    void Apply(EffectiveAppearance appearance);
}
