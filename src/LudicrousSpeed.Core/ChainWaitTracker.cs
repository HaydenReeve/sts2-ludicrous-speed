using System.Collections.Generic;
using System.Threading.Tasks;

namespace LudicrousSpeed.Core;

/// <summary>
///     Holds the chain waits (waits that vanilla Fast Mode ignores) that are running, as their tasks.
///     The game adds and reads waits on its main thread.
/// </summary>
public sealed class ChainWaitTracker
{
    private readonly List<Task> waits = [];

    /// <summary>
    ///     Whether at least one tracked chain wait has yet to complete.
    /// </summary>
    public bool IsPending
    {
        get
        {
            waits.RemoveAll(wait => wait.IsCompleted);
            return waits.Count > 0;
        }
    }

    /// <summary>
    ///     Tracks a running chain wait until its task completes.
    /// </summary>
    /// <param name="wait">The wait's task.</param>
    public void Add(Task wait)
    {
        waits.Add(wait);
    }

    public void Forget(Task wait)
    {
        waits.Remove(wait);
    }

    /// <summary>Forgets every tracked chain wait.</summary>
    public void Reset()
    {
        waits.Clear();
    }
}
