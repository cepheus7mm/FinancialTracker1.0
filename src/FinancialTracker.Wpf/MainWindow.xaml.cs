using System.Windows;
using FinancialTracker.Wpf.Shell;

namespace FinancialTracker.Wpf;

/// <summary>
/// Presents the application shell regions and delegates presentation state to a minimal shell view model.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes the main window with shell presentation state for direct construction compatibility.
    /// </summary>
    public MainWindow()
        : this(new MainWindowViewModel())
    {
    }

    /// <summary>
    /// Initializes the main window with constructor-injected shell presentation state.
    /// </summary>
    /// <param name="viewModel">The shell presentation state owned by this window lifetime.</param>
    public MainWindow(MainWindowViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        DataContext = viewModel;
        InitializeComponent();
    }
}
