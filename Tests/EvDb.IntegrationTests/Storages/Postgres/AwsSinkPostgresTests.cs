// Ignore Spelling:  Aws

namespace EvDb.Core.Tests;
using Xunit.Abstractions;

[Trait("Kind", "Integration:sink")]
[Trait("DB", "Postgres:sink")]
[Trait("Sink", "AWS")]
public class AwsSinkPostgresTests : AwsSinkBaseTests
{
    public AwsSinkPostgresTests(ITestOutputHelper output) :
        base(output, StoreType.Postgres)
    {
    }
}