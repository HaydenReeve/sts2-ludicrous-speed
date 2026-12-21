namespace LudicrousSpeed.Core;

/// <summary>
///     The Ludicrous Mode setting. Each accelerating value is the engine time-scale multiplier it
///     applies while combat resolves.
/// </summary>
public enum LudicrousLevel
{
    /// <summary>
    ///     The mod leaves the game at vanilla speed.
    /// </summary>
    Off = 0,

    /// <summary>
    ///     Waits that vanilla Fast Mode ignores run at the chain speed, hitstop is skipped, and all else
    ///     runs at vanilla speed.
    /// </summary>
    X1 = 1,

    /// <summary>
    ///     As <see cref="X1"/>, with combat resolution at twice speed.
    /// </summary>
    X2 = 2,

    /// <summary>
    ///     As <see cref="X1"/>, with combat resolution at four times speed.
    /// </summary>
    X4 = 4,
}
