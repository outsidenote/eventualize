using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace EvDb.SourceGenerator.Tests;

/// <summary>
/// Runs the EvDb generators in-process over source text, the same way the compiler does
/// during a build. Set a breakpoint anywhere in EvDb.SourceGenerator and debug a test to step
/// through generation.
/// </summary>
internal static class GeneratorHarness
{
    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.CSharp12);

    // Mirrors <ImplicitUsings>enable</ImplicitUsings> from Directory.Build.props, so test
    // sources behave like the real consuming projects.
    private const string ImplicitUsings = """
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """;

    /// <summary>
    /// Every [Generator] in EvDb.SourceGenerator, discovered by reflection so a newly added
    /// generator is covered without touching the tests.
    /// </summary>
    public static ImmutableArray<IIncrementalGenerator> AllGenerators { get; } =
        typeof(BaseGenerator).Assembly.GetTypes()
            .Where(t => !t.IsAbstract
                        && typeof(IIncrementalGenerator).IsAssignableFrom(t)
                        && t.GetCustomAttribute<GeneratorAttribute>() is not null)
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .Select(t => (IIncrementalGenerator)Activator.CreateInstance(t)!)
            .ToImmutableArray();

    // The test host's trusted platform assemblies: the .NET runtime plus everything in this
    // project's deps.json (EvDb.Core, EvDb.Abstractions and their dependencies).
    private static readonly ImmutableArray<MetadataReference> References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();

    public static CSharpCompilation CreateCompilation(params string[] sources) =>
        CSharpCompilation.Create(
            assemblyName: "EvDb.GeneratorTests.Input",
            syntaxTrees: sources.Prepend(ImplicitUsings)
                                .Select(s => CSharpSyntaxTree.ParseText(s, ParseOptions)),
            references: References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));

    /// <summary>Runs all generators over <paramref name="sources"/>.</summary>
    public static GeneratorRun Run(params string[] sources)
    {
        CSharpCompilation input = CreateCompilation(sources);

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: AllGenerators.Select(g => g.AsSourceGenerator()),
            parseOptions: ParseOptions);

        driver = driver.RunGeneratorsAndUpdateCompilation(
            input, out Compilation output, out ImmutableArray<Diagnostic> generatorDiagnostics);

        return new GeneratorRun(driver, output, generatorDiagnostics);
    }
}

/// <param name="Driver">Pass to Verify for snapshot tests.</param>
/// <param name="Output">Input compilation plus all generated trees.</param>
/// <param name="GeneratorDiagnostics">Diagnostics reported by generators (e.g. EvDb (13): MissingPartialClass).</param>
internal sealed record GeneratorRun(
    GeneratorDriver Driver,
    Compilation Output,
    ImmutableArray<Diagnostic> GeneratorDiagnostics)
{
    public GeneratorDriverRunResult Result => Driver.GetRunResult();

    /// <summary>Compiler errors in the input + generated code (what `dotnet build` would report).</summary>
    public ImmutableArray<Diagnostic> CompilationErrors =>
        Output.GetDiagnostics()
              .Where(d => d.Severity == DiagnosticSeverity.Error)
              .ToImmutableArray();
}
