using System.Diagnostics;

namespace EvDb.Core.Tests;

/// <summary>
/// ActivitySource.AddActivityListener is process-wide, so a test's listener also sees activities
/// started by every other test running in parallel. Use these helpers to scope what a test
/// observes to its own trace.
/// </summary>
public static class OtelTestHelpers
{
    /// <summary>
    /// True when the activity is part of <paramref name="traceId"/>: either it is in that trace,
    /// or it links to it. EvDb sinks start their publish activities with
    /// <see cref="OtelParentRelation.Link"/>, so those land in the change stream's trace and
    /// reach the producer's trace only through a link.
    /// </summary>
    public static bool BelongsToTrace(this Activity activity, ActivityTraceId traceId)
    {
        if (activity.TraceId == traceId)
            return true;

        foreach (ActivityLink link in activity.Links)
        {
            if (link.Context.TraceId == traceId)
                return true;
        }

        return false;
    }
}
