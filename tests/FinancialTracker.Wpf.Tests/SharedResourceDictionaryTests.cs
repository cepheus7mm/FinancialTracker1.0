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
        var dictionary = LoadDictionary("Styles", "DesignTokens.xaml");

        Assert.IsNotNull(dictionary["FontSizeHeading"]);
        Assert.IsNotNull(dictionary["StandardFontFamily"]);
        Assert.IsNotNull(dictionary["ControlCornerRadius"]);
        Assert.IsNotNull(dictionary["SpacingMedium"]);
    }

    /// <summary>
    /// Loads the control-style dictionary and verifies baseline and named text styles.
    /// </summary>
    [TestMethod]
    public void ControlStylesDictionaryLoads()
    {
        var dictionary = LoadDictionary("Styles", "ControlStyles.xaml");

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
        resources.MergedDictionaries.Add(LoadDictionary("Styles", "DesignTokens.xaml"));
        resources.MergedDictionaries.Add(LoadDictionary("Themes", "Light.xaml"));
        resources.MergedDictionaries.Add(LoadDictionary("Styles", "ControlStyles.xaml"));

        Assert.IsNotNull(resources[typeof(Button)]);
        Assert.IsNotNull(resources[typeof(TextBox)]);
        Assert.IsNotNull(resources[typeof(ComboBox)]);
        Assert.IsNotNull(resources[typeof(DataGrid)]);
        Assert.IsNotNull(resources[typeof(ListView)]);
        Assert.IsNotNull(resources["HeadingTextStyle"]);
    }

    /// <summary>
    /// Loads both theme dictionaries and verifies that their semantic theme keys match.
    /// </summary>
    [TestMethod]
    public void LightAndDarkThemeKeysHaveParity()
    {
        var light = LoadDictionary("Themes", "Light.xaml");
        var dark = LoadDictionary("Themes", "Dark.xaml");
        var expectedKeys = new[]
        {
            "SurfaceBrush",
            "PrimaryTextBrush",
            "SecondaryTextBrush",
            "AccentBrush",
            "AccentHoverBrush",
            "AccentPressedBrush",
            "AccentTextBrush",
            "BorderBrush",
            "FocusBrush",
            "DisabledBackgroundBrush",
            "DisabledTextBrush"
        };

        foreach (var key in expectedKeys)
        {
            Assert.IsNotNull(light[key], $"Light theme is missing {key}.");
            Assert.IsNotNull(dark[key], $"Dark theme is missing {key}.");
        }
    }

    private static ResourceDictionary LoadDictionary(string resourceFolder, string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "FinancialTracker.Wpf", "Resources", resourceFolder, fileName);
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
