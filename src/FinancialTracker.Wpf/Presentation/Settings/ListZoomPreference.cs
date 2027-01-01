namespace FinancialTracker.Wpf.Presentation.Settings;

/// <summary>
/// Identifies one list's independently persisted zoom percentage.
/// </summary>
public sealed class ListZoomPreference
{
    /// <summary>
    /// Creates a validated list zoom preference.
    /// </summary>
    /// <param name="listIdentifier">The stable identifier of the list.</param>
    /// <param name="percentage">The zoom percentage, from 70% to 200% in 10-point steps.</param>
    /// <exception cref="ArgumentException">The identifier is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is outside the supported range or step.</exception>
    public ListZoomPreference(string listIdentifier, int percentage)
    {
        ApplicationSettings.ValidateListZoomIdentifier(listIdentifier);
        ApplicationSettings.ValidateListZoomPercentage(percentage);
        ListIdentifier = listIdentifier;
        Percentage = percentage;
    }

    /// <summary>
    /// Gets the stable identifier of the list.
    /// </summary>
    public string ListIdentifier { get; }

    /// <summary>
    /// Gets the selected zoom percentage.
    /// </summary>
    public int Percentage { get; }
}
