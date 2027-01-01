using System.Windows;
using FinancialTracker.Wpf.Shell;

namespace FinancialTracker.Wpf;

/// <summary>
/// Presents the application shell regions and delegates presentation state to a minimal shell view model.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes the main window and its shell presentation state.
    /// </summary>
    public MainWindow()
    {
        DataContext = new MainWindowViewModel();
        InitializeComponent();
    }
}
