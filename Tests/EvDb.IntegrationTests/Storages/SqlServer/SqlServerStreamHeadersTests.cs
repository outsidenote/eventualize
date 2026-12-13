// Ignore Spelling: Sql

namespace EvDb.Core.Tests;

using Xunit.Abstractions;

[Trait("Kind", "Integration")]
[Trait("DB", "SqlServer")]
public class SqlServerStreamHeadersTests : StreamHeadersBaseTests
{
    public SqlServerStreamHeadersTests(ITestOutputHelper output) :
        base(output, StoreType.SqlServer)
    {
    }
}
