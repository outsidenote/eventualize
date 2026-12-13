// Ignore Spelling: Sql

namespace EvDb.Core.Tests;

using Cocona;
using EvDb.Adapters.Store.MongoDB;
using EvDb.Adapters.Store.Postgres;
using EvDb.Adapters.Store.SqlServer;
using EvDb.Core.Adapters;
using EvDb.Scenes;
using EvDb.UnitTests;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

public abstract class StreamHeadersBaseTests : BaseIntegrationTests
{
    protected StreamHeadersBaseTests(ITestOutputHelper output, StoreType storeType) :
        base(output, storeType)
    {
    }

    private sealed class TenantHeadersProvider : IEvDbEventHeadersProvider
    {
        public EvDbEventHeaders GetHeaders(EvDbStreamAddress stream) =>
            EvDbEventHeaders.Empty
                            .With("regula.tenant", "acme")
                            .With("regula.flags", "{\"beta\":true}");
    }

    private IEvDbSchoolStreamFactory CreateFactory(IEvDbEventHeadersProvider? provider)
    {
        var builder = CoconaApp.CreateBuilder();
        var services = builder.Services;
        services.AddEvDb()
                .AddSchoolStreamFactory(c => c.ChooseStoreAdapter(_storeType, TestingStreamStore), StorageContext)
                .DefaultSnapshotConfiguration(c => c.ChooseSnapshotAdapter(_storeType, TestingStreamStore));
        if (provider is not null)
            services.AddSingleton(provider);
        var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IEvDbSchoolStreamFactory>();
    }

    private IEvDbStorageStreamAdapter CreateReader()
    {
        string connectionString = StoreAdapterHelper.GetConnectionString(_storeType);
        return _storeType switch
        {
            StoreType.SqlServer => EvDbSqlServerStorageAdapterFactory.CreateStreamAdapter(_logger, connectionString, StorageContext, []),
            StoreType.Postgres => EvDbPostgresStorageAdapterFactory.CreateStreamAdapter(_logger, connectionString, StorageContext, []),
            StoreType.MongoDB => EvDbMongoDBStorageAdapterFactory.CreateStreamAdapter(_logger, connectionString, StorageContext, []),
            StoreType.Testing => EvDbTestingStorageAdapterFactory.CreateStreamAdapter(StorageContext, TestingStreamStore),
            _ => throw new NotImplementedException()
        };
    }

    private async Task<EvDbEvent[]> SaveAndReadBackAsync(IEvDbEventHeadersProvider? provider)
    {
        IEvDbSchoolStreamFactory factory = CreateFactory(provider);
        IEvDbSchoolStream stream = factory.Create(Steps.GenerateStreamId());
        await stream.AppendAsync(new CourseCreatedEvent(1, "Math", 30));
        await stream.AppendAsync(new CourseCreatedEvent(2, "Art", 20));
        await stream.StoreAsync();

        var cursor = new EvDbStreamCursor(stream.StreamAddress);
        var events = await CreateReader().GetEventsAsync(cursor).ToEnumerableAsync();
        return events.ToArray();
    }

    [Fact]
    public async Task Headers_round_trip_through_the_store()
    {
        EvDbEvent[] events = await SaveAndReadBackAsync(new TenantHeadersProvider());

        Assert.Equal(2, events.Length);
        Assert.All(events, e =>
        {
            Assert.Equal("acme", e.Headers["regula.tenant"]);
            Assert.Equal("{\"beta\":true}", e.Headers["regula.flags"]);
            Assert.Equal(new[] { "regula.flags", "regula.tenant" }, e.Headers.Keys);
        });
    }

    [Fact]
    public async Task Events_without_headers_read_back_empty()
    {
        EvDbEvent[] events = await SaveAndReadBackAsync(null);

        Assert.Equal(2, events.Length);
        Assert.All(events, e => Assert.True(e.Headers.IsEmpty));
    }

    [Fact]
    public async Task Stored_at_is_read_back()
    {
        EvDbEvent[] events = await SaveAndReadBackAsync(null);

        Assert.All(events, e => Assert.NotNull(e.StoredAt));
    }
}
