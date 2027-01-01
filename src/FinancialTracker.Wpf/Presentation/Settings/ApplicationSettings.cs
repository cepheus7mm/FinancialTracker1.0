using System.Collections.ObjectModel;
using FinancialTracker.Wpf.Presentation.Theming;

namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Represents immutable presentation preferences persisted separately from financial data.
/// The settings service validates persisted input before constructing this model.
/// </summary>
public sealed class ApplicationSettings
{
    /// <summary>
    /// Gets the default percentage used when a list has no saved zoom preference.
    /// </summary>
    public const int DefaultListZoomPercentage = 100;

    /// <summary>
    /// Gets the minimum supported list zoom percentage.
    /// </summary>
    public const int MinimumListZoomPercentage = 70;

    /// <summary>
    /// Gets the maximum supported list zoom percentage.
    /// </summary>
    public const int MaximumListZoomPercentage = 200;

    /// <summary>
    /// Gets the step between supported list zoom percentages.
    /// </summary>
    public const int ListZoomPercentageStep = 10;

    private readonly ReadOnlyDictionary<string, int> listZoomPercentages;

    /// <summary>
    /// Creates a settings snapshot and defensively copies its list zoom preferences.
    /// </summary>
    /// <param name="appearanceMode">The selected application appearance mode.</param>
    /// <param name="listZoomPercentages">Optional zoom percentages keyed by stable list identifiers.</param>
    /// <exception cref="ArgumentException">A mode, identifier, or zoom percentage is invalid.</exception>
    public ApplicationSettings(
        AppearanceMode appearanceMode,
        IReadOnlyDictionary<string, int>? listZoomPercentages = null)
    {
        if (!Enum.IsDefined(appearanceMode))
        {
            throw new ArgumentOutOfRangeException(nameof(appearanceMode));
        }

        var preferences = new Dictionary<string, int>(StringComparer.Ordinal);
        if (listZoomPercentages is not null)
        {
            foreach (var preference in listZoomPercentages)
            {
                ValidateListZoomIdentifier(preference.Key);
                ValidateListZoomPercentage(preference.Value);
                preferences.Add(preference.Key, preference.Value);
            }
        }

        AppearanceMode = appearanceMode;
        this.listZoomPercentages = new ReadOnlyDictionary<string, int>(preferences);
    }

    /// <summary>
    /// Gets the selected application appearance mode.
    /// </summary>
    public AppearanceMode AppearanceMode { get; }

    /// <summary>
    /// Gets an immutable view of explicitly saved list zoom percentages.
    /// </summary>
    public IReadOnlyDictionary<string, int> ListZoomPercentages => listZoomPercentages;

    /// <summary>
    /// Gets a list's saved zoom percentage or the default when no preference exists.
    /// </summary>
    /// <param name="listIdentifier">The stable identifier of the list.</param>
    /// <returns>The saved percentage, or 100 when no value is saved.</returns>
    /// <exception cref="ArgumentException">The identifier is null, empty, or whitespace.</exception>
    public int GetListZoomPercentage(string listIdentifier)
    {
        ValidateListZoomIdentifier(listIdentifier);
        return listZoomPercentages.TryGetValue(listIdentifier, out var percentage)
            ? percentage
            : DefaultListZoomPercentage;
    }

    /// <summary>
    /// Creates a snapshot with a different selected appearance mode.
    /// </summary>
    /// <param name="appearanceMode">The new selected appearance mode.</param>
    /// <returns>A new settings snapshot preserving all list zoom preferences.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The mode is not defined.</exception>
    public ApplicationSettings WithAppearanceMode(AppearanceMode appearanceMode)
    {
        return new ApplicationSettings(appearanceMode, listZoomPercentages);
    }

    /// <summary>
    /// Creates a snapshot with the supplied list zoom preference changed or added.
    /// </summary>
    /// <param name="preference">The stable list identifier and selected zoom percentage.</param>
    /// <returns>A new settings snapshot preserving unrelated preferences.</returns>
    /// <exception cref="ArgumentNullException">The preference is null.</exception>
    public ApplicationSettings WithListZoomPreference(ListZoomPreference preference)
    {
        ArgumentNullException.ThrowIfNull(preference);

        var updatedPreferences = new Dictionary<string, int>(listZoomPercentages, StringComparer.Ordinal)
        {
            [preference.ListIdentifier] = preference.Percentage,
        };

        return new ApplicationSettings(AppearanceMode, updatedPreferences);
    }

    internal static void ValidateListZoomIdentifier(string listIdentifier)
    {
        if (string.IsNullOrWhiteSpace(listIdentifier))
        {
            throw new ArgumentException("A list zoom preference requires a nonempty identifier.", nameof(listIdentifier));
        }
    }

    internal static void ValidateListZoomPercentage(int percentage)
    {
        if (percentage < MinimumListZoomPercentage ||
            percentage > MaximumListZoomPercentage ||
            (percentage - MinimumListZoomPercentage) % ListZoomPercentageStep != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage),
                percentage,
                $"List zoom must be between {MinimumListZoomPercentage}% and {MaximumListZoomPercentage}% in {ListZoomPercentageStep}-point steps.");
        }
    }
}
