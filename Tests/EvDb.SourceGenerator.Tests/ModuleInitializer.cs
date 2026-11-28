using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace EvDb.SourceGenerator.Tests;

internal static class ModuleInitializer
{
    private static readonly Regex GeneratedCodeVersion =
        new("""(GeneratedCode\("EvDb\.SourceGenerator",\s*")[^"]+(")""", RegexOptions.Compiled);

    [ModuleInitializer]
    public static void Init()
    {
        // Teaches Verify how to serialize a GeneratorDriver: one snapshot file per generated source.
        VerifySourceGenerators.Initialize();

        // Scrub values that change on every run / every release, so snapshots only fail on
        // real changes to generated code:
        //  - "// ####  GENERATED AT: 2026-11-28 16:16:23 ####" header
        //  - [GeneratedCode("EvDb.SourceGenerator","4.0.26.0")] (bumped by CI on every merge)
        VerifierSettings.ScrubLinesWithReplace(line =>
        {
            if (line.Contains("GENERATED AT:", StringComparison.Ordinal))
                return "// ####################  GENERATED AT: {scrubbed} ####################";
            return GeneratedCodeVersion.Replace(line, "$1{version}$2");
        });
    }
}
