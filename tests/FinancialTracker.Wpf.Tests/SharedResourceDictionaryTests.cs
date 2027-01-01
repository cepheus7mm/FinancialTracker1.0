using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace FinancialTracker.Wpf.Tests;

/// <summary>
/// Verifies that the shared WPF resource dictionaries load and expose semantic keys.
/// </summary>
[STATestClass]
public sealed class SharedResourceDictionaryTests
{
    /// <summary>
    /// Loads the design-token dictionary and verifies representative brushes and typography tokens.
    /// </summary>
    [TestMethod]
    public void DesignTokensDictionaryLoads()
    {
        var dictionary = LoadDictionary("DesignTokens.xaml");

        Assert.IsNotNull(dictionary["SurfaceBrush"]);
        Assert.IsNotNull(dictionary["PrimaryTextBrush"]);
        Assert.IsNotNull(dictionary["AccentBrush"]);
        Assert.IsNotNull(dictionary["BorderBrush"]);
        Assert.IsNotNull(dictionary["FontSizeHeading"]);
        Assert.IsNotNull(dictionary["StandardFontFamily"]);
    }

    /// <summary>
    /// Loads the control-style dictionary and verifies baseline and named text styles.
    /// </summary>
    [TestMethod]
    public void ControlStylesDictionaryLoads()
    {
        var dictionary = LoadDictionary("ControlStyles.xaml");

        Assert.IsTrue(dictionary.Contains(typeof(Button)));
        Assert.IsTrue(dictionary.Contains(typeof(TextBox)));
        Assert.IsTrue(dictionary.Contains(typeof(ComboBox)));
        Assert.IsTrue(dictionary.Contains(typeof(DataGrid)));
        Assert.IsTrue(dictionary.Contains(typeof(ListView)));
        Assert.IsNotNull(dictionary["HeadingTextStyle"]);
        Assert.IsNotNull(dictionary["SecondaryTextStyle"]);
    }

    /// <summary>
    /// Verifies that all named control styles exist in a single application-style resource set.
    /// </summary>
    [TestMethod]
    public void NamedControlStylesAreAvailableThroughMergedDictionaries()
    {
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(LoadDictionary("DesignTokens.xaml"));
        resources.MergedDictionaries.Add(LoadDictionary("ControlStyles.xaml"));

        Assert.IsNotNull(resources[typeof(Button)]);
        Assert.IsNotNull(resources[typeof(TextBox)]);
        Assert.IsNotNull(resources[typeof(ComboBox)]);
        Assert.IsNotNull(resources[typeof(DataGrid)]);
        Assert.IsNotNull(resources[typeof(ListView)]);
        Assert.IsNotNull(resources["HeadingTextStyle"]);
    }

    private static ResourceDictionary LoadDictionary(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "FinancialTracker.Wpf", "Resources", "Styles", fileName);
            if (File.Exists(candidate))
            {
                using var stream = File.OpenRead(candidate);
                return (ResourceDictionary)XamlReader.Load(stream);
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"Could not locate the shared WPF dictionary '{fileName}'.");
    }
}
