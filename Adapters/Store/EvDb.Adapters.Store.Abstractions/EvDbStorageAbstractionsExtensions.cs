using System.Collections.Immutable;

namespace EvDb.Core.Adapters;

public static class EvDbStorageAbstractionsExtensions
{
    /// <summary>
    /// Applies the outbox transformers and groups the messages by their shard name.
    /// </summary>
    /// <param name="messages">The messages to store.</param>
    /// <param name="transformers">
    /// Applied to every message as a pipeline, in registration order:
    /// each transformer receives the payload the previous one returned.
    /// Every message is stored once, whatever the number of transformers.
    /// </param>
    /// <returns>The transformed messages, grouped by shard.</returns>
    public static IEnumerable<IGrouping<EvDbShardName, EvDbMessageRecord>> GroupByShards(
                        this IImmutableList<EvDbMessage> messages,
                        IImmutableList<IEvDbOutboxTransformer> transformers)
    {
        if (transformers.Count != 0)
        {
            messages = messages.Select(message =>
            {
                byte[] payload = message.Payload;
                foreach (IEvDbOutboxTransformer transformer in transformers)
                {
                    payload = transformer.Transform(message.Channel,
                                                    message.MessageType,
                                                    message.EventType,
                                                    payload);
                }
                return message with { Payload = payload };
            }).ToImmutableList();
        }

        IEnumerable<IGrouping<EvDbShardName, EvDbMessageRecord>> result =
                from message in messages
                group (EvDbMessageRecord)message by message.ShardName;
        return result;
    }
}