using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Shell;

/// <summary>
/// Owns shell destination selection and exposes the active placeholder presentation.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private static readonly string[] ApprovedDestinations =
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

    private string selectedDestination = ApprovedDestinations[0];
    private PlaceholderViewModel activeContent;
    private string statusText = "Ready";

    /// <summary>
    /// Initializes the shell with Dashboard selected and one neutral active placeholder.
    /// </summary>
    public MainWindowViewModel()
    {
        Destinations = ApprovedDestinations;
        NavigationDestinations = ApprovedDestinations
            .Select(destination => new NavigationDestinationViewModel(destination, name => SelectDestination(name)))
            .ToArray();
        NavigationDestinations[0].IsSelected = true;
        activeContent = CreatePlaceholder(selectedDestination);
        SelectDestinationCommand = new ParameterRelayCommand(parameter =>
        {
            if (parameter is string destination)
            {
                SelectDestination(destination);
            }
        });
    }

    /// <summary>
    /// Gets the approved destination names for compatibility and shell presentation.
    /// </summary>
    public IReadOnlyList<string> Destinations { get; }

    /// <summary>
    /// Gets the selectable destination presentation items.
    /// </summary>
    public IReadOnlyList<NavigationDestinationViewModel> NavigationDestinations { get; }

    /// <summary>
    /// Gets the currently selected destination name.
    /// </summary>
    public string SelectedDestination
    {
        get => selectedDestination;
        private set => SetProperty(ref selectedDestination, value);
    }

    /// <summary>
    /// Gets the active placeholder ViewModel mapped to the shared placeholder view.
    /// </summary>
    public PlaceholderViewModel ActiveContent
    {
        get => activeContent;
        private set => SetProperty(ref activeContent, value);
    }

    /// <summary>
    /// Gets or sets the neutral text displayed in the application status bar.
    /// </summary>
    public string StatusText
    {
        get => statusText;
        set => SetProperty(ref statusText, value);
    }

    /// <summary>
    /// Gets a parameter-aware command that safely requests a destination selection.
    /// </summary>
    public ParameterRelayCommand SelectDestinationCommand { get; }

    /// <summary>
    /// Gets the active placeholder title for compatibility with existing shell bindings.
    /// </summary>
    public string ActiveContentTitle => ActiveContent.Title;

    /// <summary>
    /// Gets the active placeholder message for compatibility with existing shell bindings.
    /// </summary>
    public string ActiveContentMessage => ActiveContent.Message;

    /// <summary>
    /// Safely selects an approved destination and updates only navigation presentation state.
    /// </summary>
    /// <param name="destination">The requested destination name, or null.</param>
    /// <returns>True when the destination is approved and selected; otherwise false.</returns>
    public bool SelectDestination(string? destination)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            return false;
        }

        var match = ApprovedDestinations.FirstOrDefault(name =>
            string.Equals(name, destination, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            return false;
        }

        foreach (var navigationDestination in NavigationDestinations)
        {
            navigationDestination.IsSelected =
                string.Equals(navigationDestination.Name, match, StringComparison.Ordinal);
        }

        if (SelectedDestination == match)
        {
            return true;
        }

        SelectedDestination = match;
        ActiveContent = CreatePlaceholder(match);
        OnPropertyChanged(nameof(ActiveContentTitle));
        OnPropertyChanged(nameof(ActiveContentMessage));
        return true;
    }

    private static PlaceholderViewModel CreatePlaceholder(string destination)
    {
        return new PlaceholderViewModel(
            destination,
            $"This is a neutral placeholder presentation for {destination}. Feature workflows are not implemented in this navigation step.");
    }
}
