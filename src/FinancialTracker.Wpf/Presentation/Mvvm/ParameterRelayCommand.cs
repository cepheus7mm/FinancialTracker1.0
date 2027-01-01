using System.Windows.Input;

namespace FinancialTracker.Wpf.Presentation.Mvvm;

/// <summary>
/// Executes a synchronous action with the WPF command parameter.
/// </summary>
public sealed class ParameterRelayCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Func<object?, bool>? canExecute;

    /// <summary>
    /// Creates a parameter-aware relay command.
    /// </summary>
    /// <param name="execute">The action to execute with the command parameter.</param>
    /// <param name="canExecute">The optional predicate controlling availability.</param>
    public ParameterRelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
        this.canExecute = canExecute;
    }

    /// <summary>
    /// Occurs when WPF should reevaluate command availability.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command can execute for the supplied parameter.
    /// </summary>
    /// <param name="parameter">The command parameter.</param>
    /// <returns>True when enabled; otherwise false.</returns>
    public bool CanExecute(object? parameter)
    {
        return canExecute?.Invoke(parameter) ?? true;
    }

    /// <summary>
    /// Executes the action once when the command is enabled.
    /// </summary>
    /// <param name="parameter">The command parameter.</param>
    public void Execute(object? parameter)
    {
        if (CanExecute(parameter))
        {
            execute(parameter);
        }
    }

    /// <summary>
    /// Raises CanExecuteChanged synchronously on the calling thread.
    /// </summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
