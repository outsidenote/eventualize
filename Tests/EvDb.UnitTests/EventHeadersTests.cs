namespace EvDb.Core.Tests;

using Cocona;
using EvDb.MinimalStructure;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;

[Trait("Kind", "UnitTest")]
public class EventHeadersTests
{
    private readonly IEvDbStorageAdapter _storageAdapter = A.Fake<IEvDbStorageAdapter>();

    private IEvDbDemoStreamFactory CreateFactory(IEvDbEventHeadersProvider? provider)
    {
        var builder = CoconaApp.CreateBuilder();
        var services = builder.Services;
        services.AddSingleton(_storageAdapter);
        services.AddEvDb()
              .AddDemoStreamFactory(c =>
              {
                  IEvDbRegistrationContext x = c;
                  x.Services.AddKeyedScoped<IEvDbStorageStreamAdapter>(x.Address.ToString(), (_, _) => _storageAdapter);
                  x.Services.AddKeyedScoped<IEvDbStorageSnapshotAdapter>(x.Address.ToString(), (_, _) => _storageAdapter);
              });
        if (provider is not null)
            services.AddSingleton(provider);
        var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IEvDbDemoStreamFactory>();
    }

    private sealed class StubProvider : IEvDbEventHeadersProvider
    {
        public List<EvDbStreamAddress> Calls { get; } = new();

        public EvDbEventHeaders GetHeaders(EvDbStreamAddress stream)
        {
            Calls.Add(stream);
            return EvDbEventHeaders.Empty
                                   .With("tenant", "acme")
                                   .With("flags", "{\"a\":true}");
        }
    }

    [Fact]
    public async Task Append_stamps_headers_from_the_provider()
    {
        var provider = new StubProvider();
        var factory = CreateFactory(provider);
        var stream = factory.Create($"s-{Guid.NewGuid():N}");

        IEvDbEventMeta meta = await stream.AppendAsync(new Event1(1, "Person", 1));

        Assert.True(meta.Headers.TryGetValue("tenant", out var tenant));
        Assert.Equal("acme", tenant);
        Assert.Equal("{\"a\":true}", meta.Headers["flags"]);
        Assert.Equal(stream.StreamAddress, Assert.Single(provider.Calls));
        var pending = Assert.Single((stream as IEvDbStreamStoreData)!.Events);
        Assert.Equal(meta.Headers, pending.Headers);
    }

    [Fact]
    public async Task Append_without_a_provider_has_empty_headers()
    {
        var factory = CreateFactory(null);
        var stream = factory.Create($"s-{Guid.NewGuid():N}");

        IEvDbEventMeta meta = await stream.AppendAsync(new Event1(1, "Person", 1));

        Assert.True(meta.Headers.IsEmpty);
        Assert.Equal(EvDbEventHeaders.Empty, meta.Headers);
    }

    [Fact]
    public void Headers_round_trip_as_ordered_json()
    {
        var headers = EvDbEventHeaders.Empty.With("b", "2").With("a", "1");

        string? json = headers.ToJson();

        Assert.Equal("{\"a\":\"1\",\"b\":\"2\"}", json);
        Assert.Equal(headers, EvDbEventHeaders.FromJson(json));
        Assert.Equal(new[] { "a", "b" }, headers.Keys);
    }

    [Fact]
    public void Empty_headers_serialize_to_null_and_null_reads_as_empty()
    {
        Assert.Null(EvDbEventHeaders.Empty.ToJson());
        Assert.Null(default(EvDbEventHeaders).ToJson());
        Assert.Equal(EvDbEventHeaders.Empty, EvDbEventHeaders.FromJson(null));
        Assert.Equal(EvDbEventHeaders.Empty, EvDbEventHeaders.FromJson(""));
        Assert.Equal(EvDbEventHeaders.Empty, default);
    }

    [Fact]
    public void Headers_equality_is_by_content_and_case_sensitive()
    {
        var a = EvDbEventHeaders.Empty.With("k", "v");
        var b = EvDbEventHeaders.FromJson("{\"k\":\"v\"}");
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, EvDbEventHeaders.Empty.With("K", "v"));
        Assert.NotEqual(a, EvDbEventHeaders.Empty.With("k", "V"));
    }

    [Fact]
    public void Non_string_json_values_are_rejected()
    {
        Assert.Throws<System.Text.Json.JsonException>(() => EvDbEventHeaders.FromJson("{\"k\":1}"));
    }

    [Fact]
    public void Event_record_cast_carries_headers_both_ways()
    {
        var headers = EvDbEventHeaders.Empty.With("tenant", "acme");
        var e = new EvDbEvent("t", DateTimeOffset.UnixEpoch, "me", new EvDbStreamCursor("st", "id", 1), new byte[] { 1 })
        {
            Headers = headers
        };

        EvDb.Core.Adapters.EvDbEventRecord record = e;
        EvDbEvent back = record;

        Assert.Equal(headers, record.Headers);
        Assert.Equal(headers, back.Headers);
    }
}
