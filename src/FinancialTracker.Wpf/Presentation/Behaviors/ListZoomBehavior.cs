using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FinancialTracker.Wpf.Presentation.Settings;

namespace FinancialTracker.Wpf.Presentation.Behaviors;

/// <summary>
/// Provides reusable Ctrl+mouse-wheel and Ctrl+0 zoom for a focused WPF data-oriented list control.
/// </summary>
public sealed class ListZoomBehavior
{
    private static readonly ConditionalWeakTable<Control, ListZoomBehavior> Behaviors = new();

    private readonly Control control;
    private readonly ListZoomBehaviorOptions options;
    private readonly ListZoomState zoomState = new();
    private readonly ListZoomWheelAccumulator wheelAccumulator = new();
    private readonly CancellationTokenSource lifecycleCancellation = new();
    private readonly double baseFontSize;
    private readonly Thickness basePadding;
    private readonly double baseDataGridRowHeight;
    private readonly double baseDataGridColumnHeaderHeight;

    private int interactionVersion;
    private bool persistInProgress;
    private bool persistRequested;

    private ListZoomBehavior(Control control, ListZoomBehaviorOptions options)
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(options);

        this.control = control;
        this.options = options;
        baseFontSize = control.FontSize > 0 ? control.FontSize : 12d;
        basePadding = control.Padding;

        if (control is DataGrid dataGrid)
        {
            baseDataGridRowHeight = dataGrid.RowHeight > 0 ? dataGrid.RowHeight : 22d;
            baseDataGridColumnHeaderHeight = dataGrid.ColumnHeaderHeight > 0 ? dataGrid.ColumnHeaderHeight : 32d;
        }

        control.PreviewMouseWheel += OnPreviewMouseWheel;
        control.PreviewKeyDown += OnPreviewKeyDown;
        control.Unloaded += OnControlUnloaded;
        _ = InitializeAsync(lifecycleCancellation.Token);
    }

    /// <summary>
    /// Attaches one behavior instance to a control and prevents duplicate attachment.
    /// </summary>
    /// <param name="control">The list control that receives zoom input and layout changes.</param>
    /// <param name="options">The stable identifier and settings dependencies for the list.</param>
    /// <returns>The behavior attached to the control.</returns>
    public static ListZoomBehavior Attach(Control control, ListZoomBehaviorOptions options)
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(options);

        if (Behaviors.TryGetValue(control, out var existing))
        {
            return existing;
        }

        var behavior = new ListZoomBehavior(control, options);
        Behaviors.Add(control, behavior);
        return behavior;
    }

    /// <summary>
    /// Gets the list's current approved zoom percentage.
    /// </summary>
    public int Percentage => zoomState.Percentage;

    /// <summary>
    /// Resets the list to 100% and requests persistence.
    /// </summary>
    /// <returns>The resulting zoom percentage.</returns>
    public int Reset()
    {
        interactionVersion++;
        var percentage = zoomState.Reset();
        ApplyZoom(percentage);
        RequestPersistence();
        return percentage;
    }

    /// <summary>
    /// Detaches input handlers and cancels pending settings work.
    /// </summary>
    /// <returns>Void.</returns>
    public void Detach()
    {
        if (!control.Dispatcher.CheckAccess())
        {
            control.Dispatcher.BeginInvoke(Detach);
            return;
        }

        control.PreviewMouseWheel -= OnPreviewMouseWheel;
        control.PreviewKeyDown -= OnPreviewKeyDown;
        control.Unloaded -= OnControlUnloaded;
        lifecycleCancellation.Cancel();
        Behaviors.Remove(control);
    }

    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        try
        {
            var loadResult = await options.SettingsService.LoadAsync(cancellationToken).ConfigureAwait(false);
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (loadResult.Status == SettingsLoadStatus.Failed)
            {
                ReportFailure("loading list zoom settings", loadResult.Error ?? new InvalidDataException("Settings load failed."));
                ApplyZoom(ApplicationSettings.DefaultListZoomPercentage);
                return;
            }

            if (interactionVersion == 0)
            {
                var percentage = loadResult.Settings.GetListZoomPercentage(options.ListIdentifier);
                zoomState.Set(percentage);
                ApplyZoom(percentage);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            ReportFailure("loading list zoom settings", exception);
            ApplyZoom(ApplicationSettings.DefaultListZoomPercentage);
        }
    }

    private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == 0)
        {
            return;
        }

        e.Handled = true;
        var notchCount = wheelAccumulator.Add(e.Delta);
        if (notchCount == 0)
        {
            return;
        }

        interactionVersion++;
        var percentage = zoomState.Move(notchCount);
        ApplyZoom(percentage);
        RequestPersistence();
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == 0 ||
            e.Key != Key.D0 && e.Key != Key.NumPad0)
        {
            return;
        }

        e.Handled = true;
        Reset();
    }

    private void OnControlUnloaded(object sender, RoutedEventArgs e)
    {
        Detach();
    }

    private void ApplyZoom(int percentage)
    {
        if (!control.Dispatcher.CheckAccess())
        {
            control.Dispatcher.BeginInvoke(() => ApplyZoom(percentage));
            return;
        }

        var scale = percentage / 100d;
        control.FontSize = baseFontSize * scale;
        control.Padding = ScaleThickness(basePadding, scale);

        if (control is DataGrid dataGrid)
        {
            dataGrid.RowHeight = baseDataGridRowHeight * scale;
            dataGrid.ColumnHeaderHeight = baseDataGridColumnHeaderHeight * scale;
        }

        if (control is ItemsControl itemsControl)
        {
            var itemStyle = itemsControl.ItemContainerStyle is null
                ? new Style(itemsControl.ItemContainerStyle?.TargetType ?? typeof(Control))
                : new Style(itemsControl.ItemContainerStyle.TargetType, itemsControl.ItemContainerStyle);
            itemStyle.Setters.Add(new Setter(Control.FontSizeProperty, baseFontSize * scale));
            itemStyle.Setters.Add(new Setter(Control.PaddingProperty, ScaleThickness(basePadding, scale)));
            itemsControl.ItemContainerStyle = itemStyle;
        }
    }

    private static Thickness ScaleThickness(Thickness thickness, double scale)
    {
        return new Thickness(
            thickness.Left * scale,
            thickness.Top * scale,
            thickness.Right * scale,
            thickness.Bottom * scale);
    }

    private void RequestPersistence()
    {
        persistRequested = true;
        if (persistInProgress)
        {
            return;
        }

        _ = PersistLatestAsync(lifecycleCancellation.Token);
    }

    private async Task PersistLatestAsync(CancellationToken cancellationToken)
    {
        persistInProgress = true;
        try
        {
            while (persistRequested)
            {
                persistRequested = false;
                var percentage = zoomState.Percentage;
                await options.SettingsService.UpdateListZoomAsync(
                    new ListZoomPreference(options.ListIdentifier, percentage),
                    cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            persistRequested = false;
            ReportFailure("saving list zoom settings", exception);
        }
        finally
        {
            persistInProgress = false;
        }

        if (persistRequested)
        {
            RequestPersistence();
        }
    }

    private void ReportFailure(string operation, Exception exception)
    {
        options.Feedback?.ReportFailure(operation, exception);
    }
}
