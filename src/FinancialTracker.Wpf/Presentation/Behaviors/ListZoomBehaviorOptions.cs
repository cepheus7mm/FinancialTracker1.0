using FinancialTracker.Wpf.Presentation.Settings;

namespace FinancialTracker.Wpf.Presentation.Behaviors;

/// <summary>
/// Groups a stable list identifier, settings service, and optional presentation feedback for one behavior instance.
/// </summary>
public sealed class ListZoomBehaviorOptions
{
    /// <summary>
    /// Initializes list zoom behavior dependencies and stable identity.
    /// </summary>
    /// <param name="listIdentifier">A stable identifier persisted independently for this list.</param>
    /// <param name="settingsService">The existing application settings service.</param>
    /// <param name="feedback">Optional existing presentation feedback; null is allowed for test-only controls.</param>
    public ListZoomBehaviorOptions(
        string listIdentifier,
        IApplicationSettingsService settingsService,
        IListZoomFeedback? feedback = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(listIdentifier);
        ArgumentNullException.ThrowIfNull(settingsService);

        ListIdentifier = listIdentifier;
        SettingsService = settingsService;
        Feedback = feedback;
    }

    /// <summary>
    /// Gets the stable identifier used to persist this list's preference.
    /// </summary>
    public string ListIdentifier { get; }

    /// <summary>
    /// Gets the application settings service used to load and save preferences.
    /// </summary>
    public IApplicationSettingsService SettingsService { get; }

    /// <summary>
    /// Gets the optional presentation feedback boundary.
    /// </summary>
    public IListZoomFeedback? Feedback { get; }
}
