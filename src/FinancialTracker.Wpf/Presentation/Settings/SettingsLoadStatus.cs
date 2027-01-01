namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Identifies whether settings were read, defaulted because no file exists, or failed to load.
/// </summary>
public enum SettingsLoadStatus
{
    /// <summary>
    /// No settings file existed; documented defaults were selected without creating a file.
    /// </summary>
    Defaults,

    /// <summary>
    /// A valid settings file was loaded.
    /// </summary>
    Loaded,

    /// <summary>
    /// The file could not be read or validated; defaults are available and the failure is reported.
    /// </summary>
    Failed
}
