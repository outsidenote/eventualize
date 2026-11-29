using Microsoft.CodeAnalysis;
using Xunit;

namespace EvDb.SourceGenerator.Tests;

public class GeneratorTests
{
    [Fact]
    public void All_generators_are_discovered()
    {
        Assert.Equal(
            [
                nameof(EvDbGenerator),
                nameof(EvDbOutboxGenerator),
                nameof(EventPayloadGenerator),
                nameof(EventTypesGenerator),
                nameof(MessagePayloadGenerator),
                nameof(ViewGenerator),
            ],
            GeneratorHarness.AllGenerators.Select(g => g.GetType().Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Minimal_stream_generates_code_that_compiles()
    {
        GeneratorRun run = GeneratorHarness.Run(Sources.MinimalStream);

        Assert.All(run.Result.Results, r => Assert.Null(r.Exception));
        Assert.Empty(run.GeneratorDiagnostics.Where(d => d.Severity == DiagnosticSeverity.Error));
        Assert.NotEmpty(run.Result.GeneratedTrees);
        Assert.Empty(run.CompilationErrors);
    }

    [Fact]
    public void Non_partial_event_payload_is_skipped_without_error()
    {
        // By design the generators silently skip non-partial types; the user-facing error is
        // reported by the analyzer (EvDbCoreAnalyzer, EvDb1000), not by the generator.
        const string source = """
            using EvDb.Core;

            namespace EvDb.GeneratorTests;

            [EvDbDefineEventPayload("not-partial")]
            public record NotPartial(int Id);
            """;

        GeneratorRun run = GeneratorHarness.Run(source);

        Assert.All(run.Result.Results, r => Assert.Null(r.Exception));
        Assert.Empty(run.GeneratorDiagnostics);
        Assert.Empty(run.Result.GeneratedTrees);
    }

    [Fact]
    public Task Event_payload_snapshot() =>
        // First run writes *.received.cs files; accept them by renaming to *.verified.cs
        // (or `dotnet verify accept`). Later runs fail on any diff in generated output.
        Verify(GeneratorHarness.Run(Sources.Event1).Driver);

    [Fact]
    public Task Minimal_stream_snapshot() =>
        Verify(GeneratorHarness.Run(Sources.MinimalStream).Driver);
}
