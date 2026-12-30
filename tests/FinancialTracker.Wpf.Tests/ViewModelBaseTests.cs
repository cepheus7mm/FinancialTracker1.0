using FinancialTracker.Wpf.Presentation.Mvvm;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies property-change notification behavior in the MVVM foundation.
/// </summary>
[STATestClass]
public sealed class ViewModelBaseTests
{
    private sealed class TestViewModel : ViewModelBase
    {
        private string name = "";
        private int count;

        public string Name
        {
            get => name;
            set
            {
                if (SetProperty(ref name, value))
                {
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        public int Count
        {
            get => count;
            set => SetProperty(ref count, value);
        }

        public string DisplayName => $"Name: {name}";
    }

    /// <summary>
    /// Verifies actual changes raise property and dependent-property notifications.
    /// </summary>
    [TestMethod]
    public void SetPropertyRaisesNotificationsForActualChange()
    {
        var viewModel = new TestViewModel();
        var notifications = new List<string>();
        viewModel.PropertyChanged += (_, args) => notifications.Add(args.PropertyName ?? "");

        viewModel.Name = "Ada";

        CollectionAssert.AreEqual(new[] { nameof(TestViewModel.Name), nameof(TestViewModel.DisplayName) }, notifications);
    }

    /// <summary>
    /// Verifies unchanged values do not raise notifications.
    /// </summary>
    [TestMethod]
    public void SetPropertyDoesNotNotifyForUnchangedValue()
    {
        var viewModel = new TestViewModel { Name = "Ada" };
        var count = 0;
        viewModel.PropertyChanged += (_, _) => count++;

        viewModel.Name = "Ada";

        Assert.AreEqual(0, count);
    }

    /// <summary>
    /// Verifies value-type equality uses the backing field's default equality comparer.
    /// </summary>
    [TestMethod]
    public void SetPropertyUsesValueEquality()
    {
        var viewModel = new TestViewModel();
        var notifications = 0;
        viewModel.PropertyChanged += (_, _) => notifications++;

        viewModel.Count = 1;
        viewModel.Count = 1;

        Assert.AreEqual(1, notifications);
    }

    /// <summary>
    /// Verifies reference-type equality uses the default reference equality for unchanged objects.
    /// </summary>
    [TestMethod]
    public void SetPropertyUsesReferenceEquality()
    {
        var viewModel = new TestViewModel();
        var objectName = new string('A', 1);
        var count = 0;
        viewModel.PropertyChanged += (_, _) => count++;

        viewModel.Name = objectName;
        count = 0;
        viewModel.Name = objectName;

        Assert.AreEqual(0, count);
    }
}
