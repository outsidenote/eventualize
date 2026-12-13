// Ignore Spelling: Sql

namespace EvDb.Core.Tests;

using Xunit.Abstractions;

[Trait("Kind", "Integration")]
[Trait("DB", "MongoDB")]
public class MongoDBStreamHeadersTests : StreamHeadersBaseTests
{
    public MongoDBStreamHeadersTests(ITestOutputHelper output) :
        base(output, StoreType.MongoDB)
    {
    }
}
