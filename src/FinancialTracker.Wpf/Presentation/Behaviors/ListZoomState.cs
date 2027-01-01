using FinancialTracker.Wpf.Presentation.Settings;

namespace FinancialTracker.Wpf.Presentation.Behaviors;

/// <summary>
/// Represents the bounded, discrete zoom state for one list and applies the approved 70%–200% range.
/// </summary>
public sealed class ListZoomState
{
    /// <summary>
    /// Initializes a list zoom state at 100%.
    /// </summary>
    public ListZoomState()
        : this(ApplicationSettings.DefaultListZoomPercentage)
    {
    }

    /// <summary>
    /// Initializes a list zoom state with a validated percentage.
    /// </summary>
    /// <param name="percentage">The initial zoom percentage.</param>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is outside the approved discrete range.</exception>
    public ListZoomState(int percentage)
    {
        ApplicationSettings.ValidateListZoomPercentage(percentage);
        Percentage = percentage;
    }

    /// <summary>
    /// Gets the current zoom percentage.
    /// </summary>
    public int Percentage { get; private set; }

    /// <summary>
    /// Moves zoom one approved step in the requested direction.
    /// </summary>
    /// <param name="stepCount">Positive values zoom in; negative values zoom out.</param>
    /// <returns>The resulting zoom percentage.</returns>
    public int Move(int stepCount)
    {
        if (stepCount == 0)
        {
            return Percentage;
        }

        var target = Percentage + (stepCount * ApplicationSettings.ListZoomPercentageStep);
        target = Math.Clamp(target, ApplicationSettings.MinimumListZoomPercentage, ApplicationSettings.MaximumListZoomPercentage);
        Percentage = target;
        return Percentage;
    }

    /// <summary>
    /// Applies an explicit zoom percentage.
    /// </summary>
    /// <param name="percentage">The validated zoom percentage to apply.</param>
    /// <returns>The resulting zoom percentage.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is outside the approved discrete range.</exception>
    public int Set(int percentage)
    {
        ApplicationSettings.ValidateListZoomPercentage(percentage);
        Percentage = percentage;
        return Percentage;
    }

    /// <summary>
    /// Resets zoom to 100%.
    /// </summary>
    /// <returns>The reset zoom percentage.</returns>
    public int Reset()
    {
        Percentage = ApplicationSettings.DefaultListZoomPercentage;
        return Percentage;
    }
}
