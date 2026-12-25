namespace LudicrousSpeed.Core;

/// <summary>
///     The Ludicrous Mode setting. Each value above <see cref="Off"/> multiplies the game's own speed
///     while combat resolves.
/// </summary>
public enum LudicrousLevel
{
    /// <summary>
    ///     The mod leaves the game at vanilla speed.
    /// </summary>
    Off = 0,

    /// <summary>
    ///     Combat runs at the game's own speed. In Fast Mode, the mod also shortens the effect pauses that
    ///     Fast Mode misses, and skips hitstop.
    /// </summary>
    X1 = 1,

    /// <summary>
    ///     Everything in combat runs at twice the speed of <see cref="X1"/>, and the mod skips hitstop.
    /// </summary>
    X2 = 2,

    /// <summary>
    ///     Everything in combat runs at four times the speed of <see cref="X1"/>, and the mod skips
    ///     hitstop.
    /// </summary>
    X4 = 4,
}
