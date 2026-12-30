using System;
using System.Windows.Input;

namespace FinancialTracker.Wpf.Presentation.Mvvm;

/// <summary>
/// Executes a parameterless synchronous action when WPF considers the command enabled.
/// Execution exceptions are not intercepted and remain observable to the caller.
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool>? canExecute;

    /// <summary>
    /// Creates a relay command with an optional enabled predicate.
    /// </summary>
    /// <param name="execute">The action to execute.</param>
    /// <param name="canExecute">The optional predicate controlling availability.</param>
    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
        this.canExecute = canExecute;
    }

    /// <summary>
    /// Occurs when WPF should reevaluate command availability.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command is currently enabled.
    /// </summary>
    /// <param name="parameter">The unused command parameter.</param>
    /// <returns>True when enabled; otherwise false.</returns>
    public bool CanExecute(object? parameter)
    {
        return canExecute?.Invoke() ?? true;
    }

    /// <summary>
    /// Executes the action once if the command is enabled.
    /// </summary>
    /// <param name="parameter">The unused command parameter.</param>
    /// <exception cref="InvalidOperationException">Thrown when the command is disabled.</exception>
    public void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        execute();
    }

    /// <summary>
    /// Raises CanExecuteChanged synchronously on the calling thread.
    /// </summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
