using System.IO;
using System.Text.Json;
using FinancialTracker.Wpf.Presentation.Theming;

namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Persists versioned application preferences as an atomic JSON snapshot in LocalApplicationData.
/// Access is serialized so concurrent preference updates preserve unrelated values.
/// </summary>
public sealed class ApplicationSettingsService : IApplicationSettingsService
{
    private const int CurrentFormatVersion = 1;
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private readonly string settingsFilePath;
    private readonly SemaphoreSlim operationGate = new(1, 1);
    private ApplicationSettings settings = new(AppearanceMode.System);
    private SettingsLoadResult? loadResult;

    /// <summary>
    /// Creates the service using the application's LocalApplicationData settings path.
    /// </summary>
    /// <exception cref="InvalidOperationException">The LocalApplicationData directory is unavailable.</exception>
    public ApplicationSettingsService()
        : this(GetDefaultSettingsFilePath())
    {
    }

    /// <summary>
    /// Creates the service using a supplied path, primarily for isolated filesystem tests.
    /// </summary>
    /// <param name="settingsFilePath">The complete path of the JSON settings file.</param>
    /// <exception cref="ArgumentException">The path is null, empty, or whitespace.</exception>
    public ApplicationSettingsService(string settingsFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(settingsFilePath);
        this.settingsFilePath = Path.GetFullPath(settingsFilePath);
    }

    /// <inheritdoc />
    public async Task<SettingsLoadResult> LoadAsync(CancellationToken cancellationToken = default)
    {
        await operationGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (loadResult is not null)
            {
                return loadResult;
            }

            try
            {
                var json = await File.ReadAllTextAsync(settingsFilePath, cancellationToken).ConfigureAwait(false);
                settings = DeserializeSettings(json);
                loadResult = new SettingsLoadResult(SettingsLoadStatus.Loaded, settings);
            }
            catch (FileNotFoundException)
            {
                loadResult = new SettingsLoadResult(SettingsLoadStatus.Defaults, settings);
            }
            catch (DirectoryNotFoundException)
            {
                loadResult = new SettingsLoadResult(SettingsLoadStatus.Defaults, settings);
            }
            catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or JsonException)
            {
                settings = new ApplicationSettings(AppearanceMode.System);
                loadResult = new SettingsLoadResult(SettingsLoadStatus.Failed, settings, exception);
            }

            return loadResult;
        }
        finally
        {
            operationGate.Release();
        }
    }

    /// <inheritdoc />
    public async Task<ApplicationSettings> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        await operationGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            EnsureSettingsLoaded();
            return new ApplicationSettings(settings.AppearanceMode, settings.ListZoomPercentages);
        }
        finally
        {
            operationGate.Release();
        }
    }

    /// <inheritdoc />
    public async Task UpdateAppearanceModeAsync(
        AppearanceMode appearanceMode,
        CancellationToken cancellationToken = default)
    {
        await operationGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            EnsureSettingsLoaded();
            var updatedSettings = settings.WithAppearanceMode(appearanceMode);
            await SaveAsync(updatedSettings, cancellationToken).ConfigureAwait(false);
            settings = updatedSettings;
        }
        finally
        {
            operationGate.Release();
        }
    }

    /// <inheritdoc />
    public async Task UpdateListZoomAsync(
        ListZoomPreference preference,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(preference);
        await operationGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            EnsureSettingsLoaded();
            var updatedSettings = settings.WithListZoomPreference(preference);
            await SaveAsync(updatedSettings, cancellationToken).ConfigureAwait(false);
            settings = updatedSettings;
        }
        finally
        {
            operationGate.Release();
        }
    }

    private static string GetDefaultSettingsFilePath()
    {
        var localApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localApplicationData))
        {
            throw new InvalidOperationException("The LocalApplicationData directory is unavailable.");
        }

        return Path.Combine(localApplicationData, "FinancialTracker1.0", "settings.json");
    }

    private static ApplicationSettings DeserializeSettings(string json)
    {
        var document = JsonSerializer.Deserialize<SettingsDocument>(json, SerializerOptions)
            ?? throw new InvalidDataException("The settings document is empty.");

        if (document.FormatVersion != CurrentFormatVersion)
        {
            throw new InvalidDataException($"Settings format version {document.FormatVersion} is not supported.");
        }

        var appearanceMode = document.AppearanceMode switch
        {
            null => AppearanceMode.System,
            nameof(AppearanceMode.Light) => AppearanceMode.Light,
            nameof(AppearanceMode.Dark) => AppearanceMode.Dark,
            nameof(AppearanceMode.System) => AppearanceMode.System,
            _ => throw new InvalidDataException("The selected appearance mode is invalid."),
        };

        if (document.ListZoomPercentages is null)
        {
            throw new InvalidDataException("The list zoom preferences are missing.");
        }

        try
        {
            return new ApplicationSettings(appearanceMode, document.ListZoomPercentages);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException("One or more list zoom preferences are invalid.", exception);
        }
    }

    private async Task SaveAsync(ApplicationSettings updatedSettings, CancellationToken cancellationToken)
    {
        var document = new SettingsDocument
        {
            FormatVersion = CurrentFormatVersion,
            AppearanceMode = updatedSettings.AppearanceMode.ToString(),
            ListZoomPercentages = new Dictionary<string, int>(updatedSettings.ListZoomPercentages, StringComparer.Ordinal),
        };
        var json = JsonSerializer.SerializeToUtf8Bytes(document, SerializerOptions);
        var settingsDirectory = Path.GetDirectoryName(settingsFilePath)
            ?? throw new InvalidOperationException("The settings file path has no parent directory.");
        Directory.CreateDirectory(settingsDirectory);

        var temporaryFilePath = $"{settingsFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(
                temporaryFilePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(json, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporaryFilePath, settingsFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryFilePath))
            {
                File.Delete(temporaryFilePath);
            }
        }
    }

    private void EnsureSettingsLoaded()
    {
        if (loadResult is null)
        {
            throw new InvalidOperationException("Settings must be loaded before they can be read or updated.");
        }
    }

    private sealed class SettingsDocument
    {
        public int FormatVersion { get; set; }

        public string? AppearanceMode { get; set; }

        public Dictionary<string, int>? ListZoomPercentages { get; set; }
    }
}
