namespace FinancialTracker.Wpf.Presentation.Behaviors;

/// <summary>
/// Accumulates partial mouse-wheel deltas into complete 120-device-unit notches.
/// </summary>
public sealed class ListZoomWheelAccumulator
{
    private const int WheelNotchDelta = 120;
    private int accumulatedDelta;

    /// <summary>
    /// Adds a wheel delta and returns the number of complete signed notches represented.
    /// </summary>
    /// <param name="delta">A signed mouse-wheel delta.</param>
    /// <returns>A positive count for wheel-up or negative count for wheel-down.</returns>
    public int Add(int delta)
    {
        accumulatedDelta += delta;
        var direction = Math.Sign(accumulatedDelta);
        var absoluteDelta = Math.Abs(accumulatedDelta);
        var notchCount = absoluteDelta / WheelNotchDelta;

        if (notchCount == 0)
        {
            return 0;
        }

        accumulatedDelta = accumulatedDelta % WheelNotchDelta;
        return notchCount * direction;
    }
}
