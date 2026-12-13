// Ignore Spelling: Sql

namespace EvDb.Core.Tests;

using Xunit.Abstractions;

[Trait("Kind", "Integration")]
[Trait("DB", "Postgres")]
public class PostgresStreamHeadersTests : StreamHeadersBaseTests
{
    public PostgresStreamHeadersTests(ITestOutputHelper output) :
        base(output, StoreType.Postgres)
    {
    }
}
