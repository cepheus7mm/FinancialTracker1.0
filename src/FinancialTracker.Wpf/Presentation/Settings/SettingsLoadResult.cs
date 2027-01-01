namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Returns the settings snapshot and explicit outcome of a load attempt.
/// </summary>
public sealed class SettingsLoadResult
{
    /// <summary>
    /// Creates a load result with a status consistent with its optional failure.
    /// </summary>
    /// <param name="status">The outcome of reading the settings file.</param>
    /// <param name="settings">The validated settings or safe defaults.</param>
    /// <param name="error">The load failure, when the status is Failed.</param>
    /// <exception cref="ArgumentException">The status and error do not agree.</exception>
    /// <exception cref="ArgumentNullException">The settings are null.</exception>
    public SettingsLoadResult(SettingsLoadStatus status, ApplicationSettings settings, Exception? error = null)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (!Enum.IsDefined(status) || (status == SettingsLoadStatus.Failed) != (error is not null))
        {
            throw new ArgumentException("A failed load requires an error, and other outcomes must not contain one.", nameof(status));
        }

        Status = status;
        Settings = settings;
        Error = error;
    }

    /// <summary>
    /// Gets the outcome of the settings load operation.
    /// </summary>
    public SettingsLoadStatus Status { get; }

    /// <summary>
    /// Gets the validated preferences or safe defaults when loading failed or no file existed.
    /// </summary>
    public ApplicationSettings Settings { get; }

    /// <summary>
    /// Gets the observable load failure, or null when no failure occurred.
    /// </summary>
    public Exception? Error { get; }
}
