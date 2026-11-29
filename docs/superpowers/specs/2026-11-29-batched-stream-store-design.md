# Batched stream store: one round trip per save (relational adapters)

> **Status: DRAFT, for consideration.** Not approved, no approach picked, no plan yet.
> Written while fixing the SqlServer MARS bug on `upgrade/net10-dependencies`, where the short-term fix
> ("option A") made SqlServer writes sequential. This is the follow-up option ("option B") to weigh later.

## Intent

Each `StoreAsync` on a relational store writes the stream's events and its outbox messages in one
transaction. Today that takes **1 + N database round trips** (N = number of outbox shards the messages
fall into). The goal is **one round trip per save** for SqlServer and Postgres, without losing
atomicity, optimistic-concurrency detection, or telemetry.

**Why:** lower save latency, especially against a remote database (cloud, cross-AZ), where every round
trip costs a full network RTT. It also removes the last reason for the SqlServer adapter to issue more
than one command per save. That's the pattern behind the MARS bug.

## Current state

`EvDbRelationalStorageAdapter.StoreStreamAsync` (`Adapters/Store/EvDb.Adapters.Store.EvDbRelational`):

- Creates a `TransactionScope` (`TX_TIMEOUT` = 5 s, async flow enabled), then opens one connection inside
  it, so the connection enlists. Before the same branch's fix, it opened the connection first, so the scope covered nothing.
  Every save therefore now pays for a local transaction: begin and commit. A single batch could also fold those in
  (see open question 3).
- Events: `OnStoreStreamEventsAsync`, one command.
- Outbox: `StoreOutboxAsync` groups messages by shard (`GroupByShards`, after `IEvDbOutboxTransformer`s)
  and calls `OnStoreOutboxMessagesAsync` **once per shard**.
- `IsSupportConcurrentCommands`: `false` for Postgres. SqlServer was `true` until option A: it ran
  events and shard inserts concurrently on one `SqlConnection`, which relied on MARS and is not
  thread-safe ("The connection is broken and recovery is not possible"). Option A sets it to `false`.

Per adapter:

| | Events write | Outbox write (per shard) |
| --- | --- | --- |
| SqlServer | stored procedure `…InsertEventsBatch_Events` with one TVP (`@Records`) | stored procedure `…InsertOutboxBatch_{shard}` with one TVP (`@{shard}Records`) |
| Postgres | one `INSERT … SELECT unnest(@arrays…)` with array parameters | one `INSERT … unnest(…)` per shard table |

What the save reports: `StreamStoreAffected(events, IImmutableDictionary<EvDbShardName, int>)`, a
count per shard. Telemetry: `EvDb.StoreEvents` span, one `EvDb.StoreToOutbox` span per shard (tag
`shard`), and `StoreMeters.AddEvents` / `AddMessages(…, shard)`.

## Goals

- One round trip per `StoreAsync` for SqlServer and Postgres, whatever the shard count.
- Same atomicity: all events and all outbox rows commit together or not at all.
- An OCC conflict (duplicate stream offset) still surfaces as `OCCException`, detected by the existing
  `IsOccException`.
- `StreamStoreAffected` keeps its per-shard counts.
- No MARS requirement for SqlServer consumers.

## Non-goals

- MongoDB (different write model; its adapter is unaffected).
- Schema or migration changes. Reuse the existing stored procedures, TVP types and tables if possible.
- Snapshot writes (separate path).
- Changing the public API.

## Anti-goals (a failure even if it works)

- A save that can partially commit.
- Losing the per-shard telemetry signal that dashboards may rely on, without a deliberate replacement.
- Hand-built SQL with interpolated values. Everything must stay parameterized. Shard names are
  identifiers and already go through `string.Format` today; that stays bounded to known shard names.

## Constraints

- Shards are dynamic per storage context, so the statement list is built per save, not fixed.
- SqlServer TVP parameters: one parameter per shard, each named, inside the same batch.
- Npgsql supports `NpgsqlBatch` (`DbBatch`) natively: several commands, one round trip, one transaction.
- SqlClient: multi-statement command text with several `EXEC`s works on every version. Whether
  `SqlBatch` (`DbBatch`) is supported in SqlClient 6.1.x must be **verified** before relying on it.
- Test matrix: SqlClient `[6.1.8, 9.0.0)` and Npgsql `[10.0.4, 12.0.0)`. The approach must work at the
  lower bounds.

## Approaches (none picked)

1. **`DbBatch` in both adapters.** One `DbBatchCommand` for events plus one per shard, executed once.
   - Postgres: `NpgsqlBatch`, a mature, natural fit.
   - SqlServer: `SqlBatch`, if available and stable in 6.1.x; otherwise falls back to approach 2.
   - Per-statement affected counts are available through `DbBatchCommand.RecordsAffected`, which keeps
     `StreamStoreAffected` exact.
   - Shared shape in `EvDbRelationalStorageAdapter`: the adapters contribute batch commands instead
     of executing them.
2. **SqlServer: one `SqlCommand` with several `EXEC`s**:
   `EXEC InsertEventsBatch_Events @Records; EXEC InsertOutboxBatch_A @ARecords; …`, with N+1 TVP
   parameters. Works on every SqlClient version. The total row count comes back as a single number,
   so per-shard counts come from `SET NOCOUNT OFF` plus a reader over the results, or are inferred
   (see open questions).
3. **One stored procedure that takes every TVP.** Rejected: the shard set differs per context, so it
   would need a procedure per combination of shards, which means schema churn.

The likely shape is 1 for Postgres, and 1 or 2 for SqlServer depending on the `SqlBatch` check.

## Open questions (for the person deciding)

1. **Per-shard telemetry:** keep one `EvDb.StoreToOutbox` span per shard (now nested inside one
   round trip, so its duration means little), or replace them with one `EvDb.StoreStream` span that
   carries per-shard tags and events? Affects dashboards and alerts.
2. **Per-shard counts:** read them back exactly (approach 1, or 2 with a reader), or infer them as
   "rows sent", since a failed insert aborts the whole transaction anyway?
3. **Keep `TransactionScope`?** With a single batch, an explicit `DbTransaction`, or even an implicit
   single-batch transaction, may be enough. That would also drop ambient-transaction behaviour
   that consumers might rely on (enlisting EvDb in their own scope). Is that behaviour supported?
4. **Is `IsSupportConcurrentCommands` still needed** after this, or can it be removed?

## Success criteria

- All integration suites pass, including sink, stress and OTel, repeatedly in full parallel runs.
- One round trip per save, verified with SqlClient/Npgsql event counters or a packet capture.
- A BenchmarkDotNet comparison of save latency (local and with added latency) shows a gain that is
  worth the complexity. If it doesn't, drop this spec.

## Left to the builder

- Where the batch is assembled (base adapter versus per-adapter hook) and how it is named.
- Mapping the batch's exception to `IsOccException`, including which statement failed.
- Benchmark scenarios (shard counts 1, 3 and 5; batch sizes).
