using EvDb.Core.Adapters;
using System.Diagnostics;

namespace EvDb.Core.Tests;

public static class EqualityHelpers
{
    public static void AssertTelemetryContextEquals(
        this EvDbMessageRecord messageRecord,
        Activity? expected)
    {
        messageRecord.TelemetryContext.AssertJsonEquals(
            expected?.SerializeTelemetryContext() ?? EvDbTelemetryContextName.Empty);
    }
    public static void AssertTelemetryContextEquals(
        this EvDbMessageRecord messageRecord,
        EvDbTelemetryContextName expected)
    {
        messageRecord.TelemetryContext.AssertJsonEquals(expected);
    }

    public static void AssertOtelEqualsContext(
        this EvDbMessageRecord messageRecord,
        EvDbMessageRecord expected)
    {
        messageRecord.TelemetryContext.AssertJsonEquals(expected.TelemetryContext);
    }

    public static void AssertTelemetryContextEquals(
        this Activity? activity,
        EvDbTelemetryContextName expected)
    {
        EvDbTelemetryContextName value = activity?.SerializeTelemetryContext() ?? EvDbTelemetryContextName.Empty;
        value.AssertJsonEquals(expected);
    }

    /// <summary>
    /// Asserts that the stored telemetry context belongs to the caller's trace: same trace id as
    /// <paramref name="expected"/>.
    /// The span id is deliberately not compared. When something listens to EvDb's own trace source
    /// (e.g. AddEvDbInstrumentation() in production, or another test's listener), the stored
    /// context is EvDb's child span (EvDb.StoreToOutbox), not the caller's span. Both are correct.
    /// </summary>
    public static void AssertSameTrace(
        this EvDbMessageRecord messageRecord,
        Activity expected)
    {
        ActivityContext stored = messageRecord.TelemetryContext.ToTelemetryContext();
        Assert.NotEqual(default, stored.TraceId);
        Assert.Equal(expected.TraceId, stored.TraceId);
    }

    public static void AssertJsonEquals(
        this EvDbTelemetryContextName otelContext,
        EvDbTelemetryContextName expected)
    {
        bool isEquals = otelContext.JsonEquals(expected);
        Assert.True(isEquals, "OTEL Equality");
    }
}
