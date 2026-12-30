using Microsoft.Extensions.DependencyInjection;

namespace FinancialTracker.Wpf;

/// <summary>
/// Registers the presentation services owned by the WPF composition root.
/// </summary>
public static class WpfServiceCollectionExtensions
{
    /// <summary>
    /// Registers the transient initial main window used by application startup.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The configured service collection.</returns>
    public static IServiceCollection AddFinancialTrackerWpf(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<MainWindow>();
        return services;
    }
}
