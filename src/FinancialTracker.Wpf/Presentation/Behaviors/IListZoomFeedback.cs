namespace FinancialTracker.Wpf.Presentation.Behaviors;

/// <summary>
/// Provides the presentation feedback boundary used when list zoom settings cannot load or persist.
/// </summary>
public interface IListZoomFeedback
{
    /// <summary>
    /// Reports a list zoom settings operation failure to existing presentation status or dialog infrastructure.
    /// </summary>
    /// <param name="operation">The settings operation that failed.</param>
    /// <param name="exception">The exception describing the failure.</param>
    /// <returns>Void.</returns>
    void ReportFailure(string operation, Exception exception);
}
