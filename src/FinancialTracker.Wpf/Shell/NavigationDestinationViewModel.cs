using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Shell;

/// <summary>
/// Represents one selectable shell destination and its selected presentation state.
/// </summary>
public sealed class NavigationDestinationViewModel : ViewModelBase
{
    private bool isSelected;

    /// <summary>
    /// Creates a navigation destination bound to the shell selection action.
    /// </summary>
    /// <param name="name">The accessible destination name.</param>
    /// <param name="select">The shell action that validates and applies destination selection.</param>
    public NavigationDestinationViewModel(string name, Action<string> select)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ArgumentNullException.ThrowIfNull(select);
        SelectCommand = new ParameterRelayCommand(parameter =>
        {
            if (parameter is string destination)
            {
                select(destination);
            }
        });
    }

    /// <summary>
    /// Gets the destination name displayed by the shell.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets whether this destination is the active selection.
    /// </summary>
    public bool IsSelected
    {
        get => isSelected;
        set => SetProperty(ref isSelected, value);
    }

    /// <summary>
    /// Gets the command that requests selection of this destination.
    /// </summary>
    public ParameterRelayCommand SelectCommand { get; }
}
