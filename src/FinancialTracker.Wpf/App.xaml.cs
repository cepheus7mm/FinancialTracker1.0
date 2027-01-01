using System.Windows;
using FinancialTracker.Wpf.Presentation.Settings;
using FinancialTracker.Wpf.Presentation.Theming;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialTracker.Wpf;

/// <summary>
/// Owns WPF startup, service-provider creation, and orderly provider disposal.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? serviceProvider;

    /// <summary>
    /// Loads persisted presentation preferences and resolves the initial main window for display.
    /// </summary>
    /// <param name="e">The startup event data.</param>
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var services = new ServiceCollection();
            services.AddFinancialTrackerWpf();

            serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
            var settingsService = serviceProvider.GetRequiredService<IApplicationSettingsService>();
            var loadResult = await settingsService.LoadAsync();
            if (loadResult.Status == SettingsLoadStatus.Failed)
            {
                MessageBox.Show(
                    $"Application preferences could not be loaded. Safe defaults will be used.{Environment.NewLine}{Environment.NewLine}{loadResult.Error}",
                    "Settings Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            var themeService = serviceProvider.GetRequiredService<IThemeService>();
            themeService.ChangeMode(loadResult.Settings.AppearanceMode);
            MainWindow = serviceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
        }
        catch (Exception exception)
        {
            serviceProvider?.Dispose();
            serviceProvider = null;

            MessageBox.Show(
                $"Financial Tracker could not start.{Environment.NewLine}{Environment.NewLine}{exception.Message}",
                "Startup Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    /// <summary>
    /// Disposes the application-owned service provider during orderly shutdown.
    /// </summary>
    /// <param name="e">The exit event data.</param>
    protected override void OnExit(ExitEventArgs e)
    {
        serviceProvider?.Dispose();
        serviceProvider = null;
        base.OnExit(e);
    }
}

