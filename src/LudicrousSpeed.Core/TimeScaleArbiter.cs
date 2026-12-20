using System;

namespace LudicrousSpeed.Core;

/// <summary>
///     Tracks ownership of <c>Engine.TimeScale</c> so the mod leaves external changes untouched while
///     inactive and restores <c>1.0</c> when leaving an accelerated state.
/// </summary>
public sealed class TimeScaleArbiter
{
    private const double EPSILON = 0.0001;

    /// <summary>
    ///     Whether the arbiter owns the engine time scale.
    /// </summary>
    public bool OwnsTimeScale { get; private set; }

    /// <summary>
    ///     The most recent time scale this arbiter wrote.
    /// </summary>
    public double LastAppliedTimeScale { get; private set; } = 1.0;

    /// <summary>
    ///     Advances the arbiter by one frame using the game state snapshot.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     A decision stating whether to write <c>Engine.TimeScale</c> and what value to use.
    /// </returns>
    public TimeScaleDecision Step(SpeedSnapshot snapshot, SpeedConfig config)
    {
        double target = SpeedPolicy.ComputeTargetTimeScale(snapshot, config);

        if (target <= SpeedConfig.MIN_SPEED_MULTIPLIER)
            return Reset();

        if (!OwnsTimeScale || Math.Abs(LastAppliedTimeScale - target) > EPSILON)
        {
            OwnsTimeScale = true;
            LastAppliedTimeScale = target;
            return TimeScaleDecision.Apply(target);
        }

        return TimeScaleDecision.NoChange;
    }

    /// <summary>
    ///     Releases ownership and requests restoring <c>1.0</c> if the arbiter owns the engine time scale.
    /// </summary>
    /// <returns>
    ///     A restore decision when releasing ownership; otherwise <see cref="TimeScaleDecision.NoChange"/>
    ///     .
    /// </returns>
    public TimeScaleDecision Reset()
    {
        if (!OwnsTimeScale)
            return TimeScaleDecision.NoChange;

        OwnsTimeScale = false;
        LastAppliedTimeScale = 1.0;
        return TimeScaleDecision.Restore();
    }
}
