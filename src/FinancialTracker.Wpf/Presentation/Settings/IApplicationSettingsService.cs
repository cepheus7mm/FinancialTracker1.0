using System.IO;
using FinancialTracker.Wpf.Presentation.Theming;

namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Loads and updates persisted presentation preferences without depending on WPF controls or financial data.
/// </summary>
public interface IApplicationSettingsService
{
    /// <summary>
    /// Loads settings once; missing files return defaults, while read or validation failures are returned explicitly.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the file read.</param>
    /// <returns>The settings snapshot and load outcome.</returns>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task<SettingsLoadResult> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a defensive snapshot of the current in-memory settings.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel waiting for serialized access.</param>
    /// <returns>A settings snapshot that callers cannot mutate.</returns>
    /// <exception cref="InvalidOperationException">Settings have not been loaded.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task<ApplicationSettings> GetSnapshotAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes and persists the selected appearance mode while preserving list zoom preferences.
    /// </summary>
    /// <param name="appearanceMode">The selected appearance mode to persist.</param>
    /// <param name="cancellationToken">A token that can cancel waiting or file writing.</param>
    /// <returns>A task that completes after the updated snapshot is persisted.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The appearance mode is undefined.</exception>
    /// <exception cref="IOException">The settings snapshot could not be written.</exception>
    /// <exception cref="UnauthorizedAccessException">The settings file cannot be written.</exception>
    /// <exception cref="InvalidOperationException">Settings have not been loaded.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task UpdateAppearanceModeAsync(AppearanceMode appearanceMode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes and persists one list's zoom preference while preserving unrelated preferences.
    /// </summary>
    /// <param name="preference">The stable list identifier and selected zoom percentage.</param>
    /// <param name="cancellationToken">A token that can cancel waiting or file writing.</param>
    /// <returns>A task that completes after the updated snapshot is persisted.</returns>
    /// <exception cref="ArgumentNullException">The preference is null.</exception>
    /// <exception cref="ArgumentException">The list identifier is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The zoom percentage is invalid.</exception>
    /// <exception cref="IOException">The settings snapshot could not be written.</exception>
    /// <exception cref="UnauthorizedAccessException">The settings file cannot be written.</exception>
    /// <exception cref="InvalidOperationException">Settings have not been loaded.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task UpdateListZoomAsync(ListZoomPreference preference, CancellationToken cancellationToken = default);
}
