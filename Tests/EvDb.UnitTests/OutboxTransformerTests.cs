using EvDb.Core;
using EvDb.Core.Adapters;
using System.Collections.Immutable;
using System.Text;

namespace EvDb.UnitTests;

[Trait("Kind", "UnitTest")]
public sealed class OutboxTransformerTests
{
    private static readonly EvDbStreamCursor Cursor = new("domain:partition", "stream-1", 1);

    [Fact]
    public void GroupByShards_Chains_Transformers_Once_Per_Message()
    {
        IImmutableList<EvDbMessage> messages = ImmutableList.Create(
            CreateMessage("shard_a", "m1"),
            CreateMessage("shard_b", "m2"));
        IImmutableList<IEvDbOutboxTransformer> transformers = ImmutableList.Create<IEvDbOutboxTransformer>(
            new AppendTransformer("-x"),
            new AppendTransformer("-y"));

        (string Shard, string Payload)[] stored = messages.GroupByShards(transformers)
            .SelectMany(g => g.Select(m => (g.Key.ToString(), Encoding.UTF8.GetString(m.Payload.ToArray()))))
            .ToArray();

        // Each message is written once, and every transformer runs on it in registration order.
        Assert.Equal([("shard_a", "m1-x-y"), ("shard_b", "m2-x-y")], stored);
    }

    [Fact]
    public void GroupByShards_Without_Transformers_Keeps_Payloads()
    {
        IImmutableList<EvDbMessage> messages = ImmutableList.Create(CreateMessage("shard_a", "m1"));

        (string Shard, string Payload)[] stored = messages.GroupByShards(ImmutableList<IEvDbOutboxTransformer>.Empty)
            .SelectMany(g => g.Select(m => (g.Key.ToString(), Encoding.UTF8.GetString(m.Payload.ToArray()))))
            .ToArray();

        Assert.Equal([("shard_a", "m1")], stored);
    }

    private static EvDbMessage CreateMessage(string shard, string payload) =>
        new(EventType: "event",
            Channel: "channel",
            ShardName: shard,
            MessageType: "message",
            SerializeType: "json",
            CapturedAt: DateTimeOffset.UtcNow,
            CapturedBy: "test",
            StreamCursor: Cursor,
            Payload: Encoding.UTF8.GetBytes(payload));

    private sealed class AppendTransformer(string suffix) : IEvDbOutboxTransformer
    {
        public byte[] Transform(EvDbChannelName channel, string messageType, string originalEventType, byte[] payload) =>
            [.. payload, .. Encoding.UTF8.GetBytes(suffix)];
    }
}
