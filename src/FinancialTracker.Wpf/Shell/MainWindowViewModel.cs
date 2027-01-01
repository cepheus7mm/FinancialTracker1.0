using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Shell;

/// <summary>
/// Provides the minimal placeholder text used by the presentation shell.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private string activeContentTitle = "Application Content";
    private string activeContentMessage = "The active content area is ready for future presentation features.";
    private string statusText = "Ready";

    /// <summary>
    /// Gets the approved top-level destinations shown only as shell placeholders.
    /// </summary>
    public IReadOnlyList<string> Destinations { get; } =
    [
        "Dashboard",
        "Accounts",
        "Transactions",
        "Budgets",
        "Investments",
        "Reconciliation",
        "Reports",
        "Settings",
    ];

    /// <summary>
    /// Gets or sets the neutral title displayed in the active-content region.
    /// </summary>
    public string ActiveContentTitle
    {
        get => activeContentTitle;
        set => SetProperty(ref activeContentTitle, value);
    }

    /// <summary>
    /// Gets or sets the neutral description displayed in the active-content region.
    /// </summary>
    public string ActiveContentMessage
    {
        get => activeContentMessage;
        set => SetProperty(ref activeContentMessage, value);
    }

    /// <summary>
    /// Gets or sets the neutral text displayed in the application status bar.
    /// </summary>
    public string StatusText
    {
        get => statusText;
        set => SetProperty(ref statusText, value);
    }
}
