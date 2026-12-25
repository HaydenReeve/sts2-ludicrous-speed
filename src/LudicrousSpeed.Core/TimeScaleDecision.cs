namespace LudicrousSpeed.Core;

/// <summary>
///     Output of a <see cref="TimeScaleArbiter"/> step indicating whether to write
///     <c>Engine.TimeScale</c>.
/// </summary>
/// <param name="ShouldWrite">
///     Whether the caller should assign <paramref name="TimeScale"/> to the engine.
/// </param>
/// <param name="TimeScale">
///     The time scale value to write when <paramref name="ShouldWrite"/> is <see langword="true"/>.
/// </param>
/// <param name="IsAccelerating">
///     Whether the transition entered or updated an accelerated state.
/// </param>
public readonly record struct TimeScaleDecision(bool ShouldWrite, double TimeScale, bool IsAccelerating)
{
    /// <summary>
    ///     Leaves the engine time scale untouched.
    /// </summary>
    public static TimeScaleDecision NoChange { get; } = new(false, 1.0, false);

    /// <summary>Apply an accelerated time scale.</summary>
    /// <param name="timeScale">The accelerated multiplier to write.</param>
    /// <returns>A decision requesting the engine write.</returns>
    public static TimeScaleDecision Apply(double timeScale)
    {
        return new TimeScaleDecision(true, timeScale, true);
    }

    /// <summary>
    ///     Restore the normal <c>1.0</c> time scale.
    /// </summary>
    /// <returns>A decision requesting restoration.</returns>
    public static TimeScaleDecision Restore()
    {
        return new TimeScaleDecision(false, 1.0, false);
    }
}
