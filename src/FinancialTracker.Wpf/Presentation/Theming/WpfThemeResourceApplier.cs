using System.Windows;

namespace FinancialTracker.Wpf.Presentation.Theming;

/// <summary>
/// Replaces the dedicated theme ResourceDictionary in Application resources without recreating controls or windows.
/// </summary>
public sealed class WpfThemeResourceApplier : IThemeResourceApplier
{
    private const string ThemeSourcePrefix = "/Resources/Themes/";

    /// <inheritdoc />
    public void Apply(EffectiveAppearance appearance)
    {
        var application = Application.Current
            ?? throw new InvalidOperationException("A WPF Application is required to apply theme resources.");

        if (application.Dispatcher.CheckAccess())
        {
            ReplaceThemeDictionary(application, appearance);
            return;
        }

        application.Dispatcher.Invoke(() => ReplaceThemeDictionary(application, appearance));
    }

    /// <summary>
    /// Replaces the dedicated theme dictionary on the WPF UI dispatcher.
    /// </summary>
    /// <param name="application">The active WPF application.</param>
    /// <param name="appearance">The effective appearance to apply.</param>
    private static void ReplaceThemeDictionary(Application application, EffectiveAppearance appearance)
    {
        var dictionaries = application.Resources.MergedDictionaries;
        var themeIndex = -1;

        for (var index = 0; index < dictionaries.Count; index++)
        {
            var source = dictionaries[index].Source?.OriginalString;
            if (source?.StartsWith(ThemeSourcePrefix, StringComparison.OrdinalIgnoreCase) == true)
            {
                themeIndex = index;
                break;
            }
        }

        var sourceFile = appearance == EffectiveAppearance.Dark
            ? "/Resources/Themes/Dark.xaml"
            : "/Resources/Themes/Light.xaml";
        var themeDictionary = new ResourceDictionary { Source = new Uri(sourceFile, UriKind.Relative) };

        if (themeIndex >= 0)
        {
            dictionaries[themeIndex] = themeDictionary;
        }
        else
        {
            dictionaries.Insert(1, themeDictionary);
        }
    }
}
