using System.Threading;

namespace LudicrousSpeed.Core;

/// <summary>
///     Counts the chain waits (waits that vanilla Fast Mode ignores) that are running. A wait that
///     began before the last <see cref="Reset"/> leaves the count untouched when it ends.
/// </summary>
public sealed class ChainWaitTracker
{
    private readonly Lock gate = new();
    private long generation;
    private int pending;

    /// <summary>
    ///     Whether at least one chain wait is running.
    /// </summary>
    public bool IsPending
    {
        get
        {
            lock (gate)
                return pending > 0;
        }
    }

    /// <summary>Records the start of a chain wait.</summary>
    /// <returns>
    ///     The token to pass to <see cref="End"/> when the wait finishes.
    /// </returns>
    public long Begin()
    {
        lock (gate)
        {
            pending++;
            return generation;
        }
    }

    /// <summary>Records the end of a chain wait.</summary>
    /// <param name="token">The token <see cref="Begin"/> returned.</param>
    public void End(long token)
    {
        lock (gate)
        {
            if (token == generation && pending > 0)
                pending--;
        }
    }

    /// <summary>Forgets every running chain wait.</summary>
    public void Reset()
    {
        lock (gate)
        {
            if (pending == 0)
                return;

            pending = 0;
            generation++;
        }
    }
}
