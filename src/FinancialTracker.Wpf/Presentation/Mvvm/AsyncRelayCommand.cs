using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FinancialTracker.Wpf.Presentation.Mvvm;

/// <summary>
/// Executes a parameterless asynchronous command.
/// Prevents concurrent execution and supports cancellation.
/// Exposes execution state and failures through property notifications.
/// Instances are intended to be used on the WPF UI thread.
/// </summary>
public sealed class AsyncRelayCommand : ViewModelBase, ICommand
{
    private readonly Func<CancellationToken, Task> execute;
    private readonly Func<bool>? canExecute;

    private CancellationTokenSource? cancellationTokenSource;
    private Task executionTask = Task.CompletedTask;
    private bool isExecuting;
    private bool wasCanceled;
    private Exception? lastException;

    /// <summary>
    /// Initializes an asynchronous command.
    /// </summary>
    /// <param name="execute">
    /// The asynchronous operation to execute.
    /// </param>
    /// <param name="canExecute">
    /// Optional predicate controlling command availability.
    /// </param>
    public AsyncRelayCommand(
        Func<CancellationToken, Task> execute,
        Func<bool>? canExecute = null)
    {
        this.execute = execute
            ?? throw new ArgumentNullException(nameof(execute));

        this.canExecute = canExecute;
    }

    /// <summary>
    /// Occurs when command availability changes.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Gets whether the command is currently executing.
    /// </summary>
    public bool IsExecuting
    {
        get => isExecuting;
        private set
        {
            if (SetProperty(ref isExecuting, value))
            {
                RaiseCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets the current or most recent execution task.
    /// </summary>
    public Task ExecutionTask
    {
        get => executionTask;
        private set => SetProperty(ref executionTask, value);
    }

    /// <summary>
    /// Gets the exception from the most recent failed execution.
    /// </summary>
    public Exception? LastException
    {
        get => lastException;
        private set => SetProperty(ref lastException, value);
    }

    /// <summary>
    /// Gets whether the most recent execution was canceled.
    /// </summary>
    public bool WasCanceled
    {
        get => wasCanceled;
        private set => SetProperty(ref wasCanceled, value);
    }

    /// <summary>
    /// Determines whether the command can execute.
    /// </summary>
    /// <param name="parameter">Unused command parameter.</param>
    /// <returns>True when execution is permitted.</returns>
    public bool CanExecute(object? parameter)
    {
        return !IsExecuting && (canExecute?.Invoke() ?? true);
    }

    /// <summary>
    /// Starts execution through the ICommand interface.
    /// Exceptions are observed and recorded by ExecuteAsync.
    /// </summary>
    /// <param name="parameter">Unused command parameter.</param>
    public async void Execute(object? parameter)
    {
        try
        {
            await ExecuteAsync(CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            // Cancellation is an expected outcome.
        }
        catch (Exception)
        {
            // Failure is available through LastException.
        }
    }

    /// <summary>
    /// Executes the asynchronous operation.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional external cancellation token.
    /// </param>
    /// <returns>A task representing the operation.</returns>
    /// <exception cref="OperationCanceledException">
    /// The operation was canceled.
    /// </exception>
    /// <exception cref="Exception">
    /// The operation failed.
    /// </exception>
    public Task ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        if (!CanExecute(null))
        {
            return Task.CompletedTask;
        }

        LastException = null;
        WasCanceled = false;

        cancellationTokenSource?.Dispose();

        cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        IsExecuting = true;

        ExecutionTask = RunAsync(cancellationTokenSource.Token);

        return ExecutionTask;
    }

    /// <summary>
    /// Requests cancellation of the active operation.
    /// </summary>
    public void Cancel()
    {
        if (IsExecuting)
        {
            cancellationTokenSource?.Cancel();
            IsExecuting = false;
        }
    }

    /// <summary>
    /// Notifies WPF that command availability may have changed.
    /// </summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Executes the operation and maintains execution state.
    /// </summary>
    /// <param name="cancellationToken">
    /// Token controlling cancellation.
    /// </param>
    /// <returns>A task representing execution.</returns>
    private async Task RunAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await execute(cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            WasCanceled = true;
            throw;
        }
        catch (Exception exception)
        {
            LastException = exception;
            throw;
        }
        finally
        {
            IsExecuting = false;

            cancellationTokenSource?.Dispose();
            cancellationTokenSource = null;
        }
    }
}
