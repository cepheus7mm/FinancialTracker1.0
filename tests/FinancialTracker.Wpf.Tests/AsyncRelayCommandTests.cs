using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies asynchronous relay-command execution, cancellation, and failure behavior.
/// </summary>
[STATestClass]
public sealed class AsyncRelayCommandTests
{
    /// <summary>
    /// Verifies construction rejects a missing action.
    /// </summary>
    [TestMethod]
    public void ConstructorRejectsNullAction()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new AsyncRelayCommand(null!));
    }

    /// <summary>
    /// Verifies execution can be awaited and resets to completed state.
    /// </summary>
    [TestMethod]
    public async Task ExecutionCompletesAndCanBeAwaited()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var command = new AsyncRelayCommand(async _ => await completion.Task);

        var task = command.ExecuteAsync(CancellationToken.None);
        completion.SetResult();
        await task;

        Assert.IsFalse(command.IsExecuting);
        Assert.IsTrue(command.CanExecute(null));
        Assert.IsNull(command.LastException);
        Assert.IsFalse(command.WasCanceled);
    }

    /// <summary>
    /// Verifies running state and availability notifications transition deterministically.
    /// </summary>
    [TestMethod]
    public async Task RunningStateControlsCanExecuteAndNotifications()
    {
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var command = new AsyncRelayCommand(async _ =>
        {
            entered.SetResult();
            await completion.Task;
        });
        var notificationCount = 0;
        command.CanExecuteChanged += (_, _) => notificationCount++;

        var task = command.ExecuteAsync(CancellationToken.None);
        await entered.Task;

        Assert.IsTrue(command.IsExecuting);
        Assert.IsFalse(command.CanExecute(null));
        Assert.AreEqual(1, notificationCount);

        completion.SetResult();
        await task;

        Assert.IsFalse(command.IsExecuting);
        Assert.IsTrue(command.CanExecute(null));
        Assert.AreEqual(2, notificationCount);
    }

    /// <summary>
    /// Verifies overlapping executions return the same task and do not start twice.
    /// </summary>
    [TestMethod]
    public async Task ConcurrentExecutionIsBlocked()
    {
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var invocationCount = 0;
        var command = new AsyncRelayCommand(async _ =>
        {
            invocationCount++;
            entered.SetResult();
            await completion.Task;
        });

        var first = command.ExecuteAsync(CancellationToken.None);
        await entered.Task;
        var second = command.ExecuteAsync(CancellationToken.None);

        Assert.AreSame(first, second);
        Assert.AreEqual(1, invocationCount);

        completion.SetResult();
        await first;
    }

    /// <summary>
    /// Verifies cancellation reaches the action and restores completed state.
    /// </summary>
    [TestMethod]
    public async Task CancellationPropagatesAndRestoresState()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var observedCanceled = false;
        var command = new AsyncRelayCommand(async token =>
        {
            started.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        });

        var task = command.ExecuteAsync(CancellationToken.None);
        await started.Task;
        command.Cancel();

        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            observedCanceled = true;
        }

        Assert.IsFalse(observedCanceled);
        Assert.IsTrue(command.WasCanceled);
        Assert.IsFalse(command.IsExecuting);
        Assert.IsTrue(command.CanExecute(null));
    }

    /// <summary>
    /// Verifies external cancellation propagates and is marked distinctly from failure.
    /// </summary>
    [TestMethod]
    public async Task ExternalCancellationPropagatesToToken()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationToken received = default;
        var command = new AsyncRelayCommand(async token =>
        {
            received = token;
            started.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        });

        using var source = new CancellationTokenSource();
        var task = command.ExecuteAsync(source.Token);
        await started.Task;
        source.Cancel();

        await task;

        Assert.IsTrue(received.IsCancellationRequested);
        Assert.IsTrue(command.WasCanceled);
        Assert.IsNull(command.LastException);
    }

    /// <summary>
    /// Verifies faults are recorded and still observable through the public task path.
    /// </summary>
    [TestMethod]
    public async Task FailureIsRecordedAndObservable()
    {
        var command = new AsyncRelayCommand(_ => Task.FromException(new InvalidOperationException("test failure")));

        var task = command.ExecuteAsync(CancellationToken.None);

        InvalidOperationException? exception = null;
        try
        {
            await task;
        }
        catch (InvalidOperationException caught)
        {
            exception = caught;
        }

        Assert.IsNotNull(exception);
        Assert.AreEqual("test failure", exception!.Message);
        Assert.AreEqual("test failure", command.LastException?.Message);
        Assert.IsFalse(command.IsExecuting);
        Assert.IsTrue(command.CanExecute(null));
        Assert.IsFalse(command.WasCanceled);
    }

    /// <summary>
    /// Verifies the ICommand adapter observes faults without leaving the task unobserved.
    /// </summary>
    [TestMethod]
    public async Task ICommandFailureIsObservedAndStateReset()
    {
        var command = new AsyncRelayCommand(_ => Task.FromException(new InvalidOperationException("test failure")));

        command.Execute(null);
        await command.ExecutionTask.ContinueWith(_ => { }, TaskScheduler.Default);

        Assert.AreEqual("test failure", command.LastException?.Message);
        Assert.IsFalse(command.IsExecuting);
        Assert.IsTrue(command.CanExecute(null));
    }

    /// <summary>
    /// Verifies predicate and running state both control CanExecute.
    /// </summary>
    [TestMethod]
    public async Task PredicateAndRunningStateControlCanExecute()
    {
        var enabled = false;
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var command = new AsyncRelayCommand(_ => completion.Task, () => enabled);

        Assert.IsFalse(command.CanExecute(null));
        enabled = true;
        Assert.IsTrue(command.CanExecute(null));

        var task = command.ExecuteAsync(CancellationToken.None);
        Assert.IsFalse(command.CanExecute(null));

        completion.SetResult();
        await task;
    }
}
