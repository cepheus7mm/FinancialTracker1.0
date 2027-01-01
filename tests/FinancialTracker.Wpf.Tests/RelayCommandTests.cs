using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies synchronous relay-command behavior.
/// </summary>
[STATestClass]
public sealed class RelayCommandTests
{
    /// <summary>
    /// Verifies construction rejects a missing action.
    /// </summary>
    [TestMethod]
    public void ConstructorRejectsNullAction()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new RelayCommand(null!));
    }

    /// <summary>
    /// Verifies an enabled command executes exactly once.
    /// </summary>
    [TestMethod]
    public void ExecuteInvokesActionOnceWhenEnabled()
    {
        var count = 0;
        var command = new RelayCommand(() => count++);

        command.Execute(null);

        Assert.AreEqual(1, count);
    }

    /// <summary>
    /// Verifies disabled commands do not execute.
    /// </summary>
    [TestMethod]
    public void ExecuteDoesNotInvokeDisabledAction()
    {
        var count = 0;
        var command = new RelayCommand(() => count++, () => false);

        command.Execute(null);

        Assert.AreEqual(0, count);
    }

    /// <summary>
    /// Verifies parameter-aware relay commands pass WPF parameters to actions.
    /// </summary>
    [TestMethod]
    public void ParameterAwareCommandPassesParameter()
    {
        object? received = null;
        var command = new ParameterRelayCommand(parameter => received = parameter);

        command.Execute("Accounts");

        Assert.AreEqual("Accounts", received);
    }

    /// <summary>
    /// Verifies predicates control CanExecute.
    /// </summary>
    [TestMethod]
    public void PredicateControlsCanExecute()
    {
        var enabled = false;
        var command = new RelayCommand(() => { }, () => enabled);

        Assert.IsFalse(command.CanExecute(null));
        enabled = true;
        Assert.IsTrue(command.CanExecute(null));
    }

    /// <summary>
    /// Verifies callers can observe CanExecuteChanged notifications.
    /// </summary>
    [TestMethod]
    public void RaiseCanExecuteChangedNotifiesSubscribers()
    {
        var command = new RelayCommand(() => { });
        var notifications = 0;
        command.CanExecuteChanged += (_, _) => notifications++;

        command.RaiseCanExecuteChanged();

        Assert.AreEqual(1, notifications);
    }

    /// <summary>
    /// Verifies action exceptions remain observable to the Execute caller.
    /// </summary>
    [TestMethod]
    public void ExecutePreservesActionException()
    {
        var command = new RelayCommand(() => throw new InvalidOperationException("test failure"));

        Assert.ThrowsExactly<InvalidOperationException>(() => command.Execute(null));
    }
}
