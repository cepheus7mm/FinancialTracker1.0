using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Shell;

/// <summary>
/// Provides neutral placeholder text for a selected shell destination.
/// </summary>
public sealed class PlaceholderViewModel : ViewModelBase
{
    private string title;
    private string message;

    /// <summary>
    /// Creates a placeholder presentation for the named destination.
    /// </summary>
    /// <param name="title">The destination title.</param>
    /// <param name="message">The neutral placeholder explanation.</param>
    public PlaceholderViewModel(string title, string message)
    {
        this.title = title ?? throw new ArgumentNullException(nameof(title));
        this.message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>
    /// Gets or sets the placeholder destination title.
    /// </summary>
    public string Title
    {
        get => title;
        set => SetProperty(ref title, value);
    }

    /// <summary>
    /// Gets or sets the neutral placeholder explanation.
    /// </summary>
    public string Message
    {
        get => message;
        set => SetProperty(ref message, value);
    }
}
