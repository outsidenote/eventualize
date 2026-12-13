# Changelog

All notable changes to EvDb are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [5.1.0] - Unreleased

### Added

- **Event headers.** Events carry application-defined string headers, `IEvDbEventMeta.Headers` (`EvDbEventHeaders`), stamped
  when the event is appended by an optional `IEvDbEventHeadersProvider` registered in the service collection.
  Use it for metadata that belongs to every event, such as a tenant, feature flags or a correlation id.
  - Generated stream factories take an optional `IEvDbEventHeadersProvider? headersProvider = null`, so DI injects it when
    registered. Without a provider, headers are empty.
  - `EvDbEventHeaders` is an immutable, ordinal, sorted map of strings; `ToJson()` writes a JSON object of strings with keys in
    ordinal order (`null` when empty) and `FromJson` reads it back.
  - Stored by every adapter: a `headers` column (Postgres `JSON NULL`, SQL Server `NVARCHAR(MAX) NULL`), a `headers`
    sub-document in MongoDB, and in memory in the Testing adapter. Outbox messages do not carry headers.
  - **Upgrading an existing relational store:** new environments get the column from the admin scripts. For an existing one:
    - Postgres: `ALTER TABLE <prefix>events ADD COLUMN headers JSON NULL;`
    - SQL Server: `ALTER TABLE <prefix>events ADD headers NVARCHAR(MAX) NULL;`, then drop and re-create
      `<prefix>InsertEventsBatch_Events` and `<prefix>EventsTableType` from the 5.1.0 admin script (the table type gains a
      trailing `headers NVARCHAR(MAX) NULL` column).

### Fixed

- **SQL Server reads `StoredAt`.** Events read back from SQL Server had a null `StoredAt`; the query now selects it, as Postgres
  and MongoDB already did.

- **Generated code no longer references `TimeProvider.System`.** Generated stream factories, view factories and views pass the
  caller's `TimeProvider?` through unchanged, and `EvDb.Core` substitutes `TimeProvider.System` for `null` inside its own assembly.
  - Consumers that ban `TimeProvider.System` (for example with `Microsoft.CodeAnalysis.BannedApiAnalyzers`, RS0030) can now compile
    generated code without suppressions.
  - The `EvDbView` constructors now accept `TimeProvider?`. Behaviour is unchanged for callers that pass nothing.

## [5.0.1] - Unreleased

### Fixed

- **`EvDb.Net.*` packages depend on `EvDb.Net.*` ids.** In 5.0.0 they still depended on the unprefixed ids,
  for example `EvDb.Net.Core` on `EvDb.Abstractions` 5.0.0 and `EvDb.Net.Adapters.Store.EvDbPostgres` on
  `EvDb.Adapters.Store.EvDbRelational` 5.0.0, which do not exist, so restoring any of them failed with NU1102.
  - Cause: the release workflow restored without `-p:EvDbPackagePrefix` and built `--no-restore` with it;
    pack reads the ids of project-reference dependencies from the restore output.
  - The workflow now passes the prefix to restore and build, and a new step fails the release before anything is
    pushed when a package depends on an `EvDb.*` id outside the prefix.
  - Use 5.0.1 or later; 5.0.0 of the `EvDb.Net.*` line cannot be restored.

## [5.0.0] - Unreleased

Released as a new major version: see Breaking.

### Breaking

- **Target framework is now `net10.0` (was `net8.0`).** .NET 8 and .NET 9 reached end of support on 2026-11-10.
  Applications on .NET 10 or .NET 11 can consume the packages; applications still on .NET 8 cannot.
- **Building the repo requires the .NET 10 SDK or later.** C# `LangVersion` is 14.0.
- **The source generator is compiled against Roslyn 5.0**, so it needs a compiler from the .NET 10 SDK or later.
  With an older compiler it is not loaded; you get warning CS9057 and missing generated types.
- **Array-typed record members now compare by content, not by reference.** They use Generator.Equals `[OrderedEquality]`: same elements in the same order.
  - Affected: `EvDbStoredSnapshotData.State`, `EvDbStoredSnapshotResult.State` (`byte[]`) and `EvDbAdminQueryTemplates.CreateEnvironment` (`string[]`).
  - Two snapshots with identical state bytes in different arrays are now equal and have the same hash code. Before, they were not equal.
  - `Equals` and `GetHashCode` now walk the whole array.

### Changed

- **All NuGet dependencies were upgraded to their latest compatible versions**, and versions are now managed in one place:
  [`Directory.Packages.props`](Directory.Packages.props) (NuGet Central Package Management, with transitive pinning).
  - Projects reference packages without a `Version` attribute.
  - Every package, direct or transitive, resolves to exactly one version across the repo.
- **Dependency versions are published as ranges `[built-against, first-untested-major)`**, for example `OpenTelemetry.Api [1.21.0, 2.0.0)`.
  - Consumers can move to any newer minor or patch release of a dependency, or to a newer major we have tested, without NuGet conflicts (NU1107 error, NU1608 warning).
  - Untested majors stay out.
  - Our own build still resolves exactly the lower bound, because NuGet picks the lowest version in a range.
  - 0.x packages are capped at the next minor.
- **Version policy (see the header of `Directory.Packages.props`):**

  | Dependency | Built against | Also tested with | Published range |
  | --- | --- | --- | --- |
  | `Microsoft.Extensions.*` (platform packages) | 10.0.15 | 11.0.0 | `[10.0.15, 12.0.0)` |
  | `Microsoft.Extensions.Resilience`, `Telemetry.Abstractions` | 11.0.1 | — | `[11.0.1, 12.0.0)` |
  | `Npgsql`, `Npgsql.OpenTelemetry` | 10.0.4 | 11.0.0 | `[10.0.4, 12.0.0)` |
  | `Microsoft.Data.SqlClient` | 6.1.8 (EF Core 10) | 7.1.2 (EF Core 11 line), 8.0.0 | `[6.1.8, 9.0.0)` |
  | Everything else | latest stable | — | next major |

  - Roslyn stays on 5.0.
  - EF Core and Npgsql EF Core are used only by the tests and stay on 10.x, because their 11.x versions require `net11.0`.
- **Notable upgrades:**
  - Generator.Equals 3.2.1 → 4.1.0
  - OpenTelemetry 1.12 → 1.21 (fixes a moderate advisory in `OpenTelemetry.Api` 1.12.0)
  - Testcontainers 4.17
  - Npgsql 10
  - MongoDB.Driver 3.14
  - AWS SDK 4.1
  - Confluent.Kafka 2.16
  - Roslyn 4.11 → 5.0
- **Generator.Equals v4 compatibility:** every property that its new GE001 warning flags now declares its equality explicitly.
  - Upgrading from v3 to v4 changed no equality semantics: v3 and v4 compare the same members with the same comparers for all 15 types.
  - `[DefaultEquality]` on `EvDbEvent.Payload`, `EvDbEvent.TelemetryContext`, `EvDbMessage.Payload` and `EvDbMessage.TelemetryContext`.
    These are named-type structs with their own content-based `IEquatable`. GE001 flags them only because they implement `IEnumerable<byte>`. The attribute changes no behaviour.
  - `[OrderedEquality]` on the array members; see Breaking.
  - v4 also generates a nested `EqualityComparer` and an `Inequalities(x, y)` method on every `[Equatable]` type, which reports which members differ.

### Compatibility for consumers on .NET 11

The packages target `net10.0` only, and .NET 11 applications consume them as they are. We verified this by restoring, building and running consumer apps against locally packed EvDb packages:

| Consumer | Adds | Result |
| --- | --- | --- |
| net10.0 + `EvDb.Core` | `Microsoft.Extensions.Hosting` 11.0.0 | clean (before the range change: NU1107, restore failed) |
| net10.0 + SNS sink | `Microsoft.Extensions.Caching.Memory` 11.0.0 | clean, runs (before: NU1107) |
| net10.0 + Postgres adapter | `Npgsql` 11.0.0 | clean (before: NU1107) |
| net11.0 + Postgres adapter | `Npgsql` 11.0.0, as EF Core 11 pulls in | clean (before: NU1608) |
| net11.0 + SqlServer adapter | `Microsoft.Data.SqlClient` 7.1.1, as EF Core 11 pulls in | clean of EvDb conflicts (before: NU1608) |
| ASP.NET Core / console / worker on net11.0 + `EvDb.Core` | — | clean. The Microsoft.Extensions abstractions load from the .NET 11 shared framework (11.0.0) |

- **SqlClient 7.1.1 vulnerability:** 7.1.1, the version EF Core 11 references, pulls in `System.Security.Cryptography.Pkcs` 9.0.18, which has known moderate and high severity advisories. This comes from SqlClient, not EvDb. SqlClient 7.1.2, which we tested, restores without advisories.
- **Runtime async (.NET 11):** EvDb's own async methods are compiled for `net10.0` as classic state machines, and they stay that way on .NET 11. Runtime async is decided at compile time, and even a `net11.0` project needs `<Features>runtime-async=on</Features>`.
  What consumers still get: the .NET 11 libraries already use it, and code our source generator emits is compiled in the consumer's project, so it follows their setting.
  Multi-targeting is deferred to .NET 12.

### Removed

- **Package references that are now built into .NET 10 or the SDK, or were unused:**
  - `Microsoft.SourceLink.GitHub` (SourceLink is built into the SDK)
  - `System.Linq.Async` (`System.Linq.AsyncEnumerable` is part of the .NET 10 BCL)
  - `System.Text.Json` (in the shared framework)
  - `System.Threading.Tasks.Dataflow` (in the shared framework)
  - `Microsoft.Extensions.Caching.Memory`, from the web API test hosts
  - `System.Data.SqlClient`, which was unused
- **Dead internal source-generator helpers** `ToSyntaxNode` and `ToType(Compilation)`. They triggered analyzer warning RS1039.
- **Test, demo and benchmark projects are no longer published to NuGet.** Every release used to publish these packages:
  - `MongoDbPaternsBenchmark`
  - `EvDb.DemoWebApi`
  - `EvDb.StressTestsConsole`
  - `EvDb.StressTestsWebApi`
  - `EvDb.StructuresValidation.Abstractions`, `.Repositories`, `.Services` and `.WebApi`

  `Tests/Directory.Build.props` and `Benchmarks/Directory.Build.props` set `IsPackable` to `false` for every project in those folders, including future ones. Their versions up to 4.0.26 (495 in all) are still listed on nuget.org. [`scripts/unlist-non-library-packages.sh`](scripts/unlist-non-library-packages.sh) unlists them.
  - Without arguments it is a dry run that only lists what it would unlist.
  - With `--apply` it unlists, using a key with the "Unlist package" scope from the `NUGET_API_KEY` environment variable.
  - It skips versions that are already unlisted and waits out rate limits, so it can be re-run.

### Added

- **`Tests/EvDb.SourceGenerator.Tests`:** an in-process test harness for the source generators.
  - Uses the Roslyn `CSharpGeneratorDriver`, so you can step through generator code in the debugger.
  - Verifies that the generated code compiles.
  - Snapshot-tests the generated output with Verify (`*.verified.cs`).
- **VS Code C# environment:**
  - Recommended extensions (C# Dev Kit).
  - Settings.
  - Build, test, generator and database tasks.
  - A debugger attach configuration.
- **CI runs the source generator tests.**
- **`global.net10.json`:** an SDK pin template, `10.0.100` with `latestFeature` roll-forward. `global.net8.json` and `global.net9.json` were removed.
- **Draft design: one round trip per save** (`docs/superpowers/specs/2026-11-29-batched-stream-store-design.md`). For consideration only; not approved or planned.

### Fixed

All the bugs below were already on `main`. The first three surfaced while running every suite repeatedly in full parallel runs.

- **SqlServer and Postgres saves are atomic.** `StoreAsync` opened its connection *before* creating its `TransactionScope`. A connection enlists only in the transaction that is ambient when it opens, so without a caller transaction the scope covered nothing: events and outbox messages committed separately. If the outbox write failed, the events stayed committed and their messages were lost.
  - The connection now opens inside the scope.
  - Each save without a caller transaction now runs in a local database transaction (begin and commit), and the adapter's 5 s transaction timeout now applies to it.
  - Saves inside a caller's `TransactionScope` behave as before.
  - MongoDB was not affected; it already used a session transaction.
- **`StoreAsync` no longer hangs when opening a connection fails.** The connection retry loop never incremented its retry counter.
  - SqlServer retried *any* open failure forever, with no delay. The process sat at full CPU while the database was idle.
  - One trigger: a save inside a caller `TransactionScope` that had already timed out.
  - Postgres retried "too many connections" (`53300`) forever.
  - Now:
    - the counter increments, so the retry limit and back-off apply as designed;
    - a connection whose open failed is disposed;
    - nothing is retried once the ambient transaction is aborted, because no retry can succeed.
- **SqlServer no longer runs a save's commands concurrently on one connection.** The events insert and the outbox inserts for each shard ran at the same time on one `SqlConnection`. That relies on MARS, which is not thread-safe, and it intermittently failed with "The connection is broken and recovery is not possible".
  - Commands now run one after another, as they already did for Postgres. The server ran them one at a time anyway.
  - `MultipleActiveResultSets=True` is no longer required in SqlServer connection strings.
- **Outbox transformers are chained, and each message is stored once.** With two or more `IEvDbOutboxTransformer`s registered, every outbox message was stored once *per transformer*, and each copy was transformed by only one of them. SqlServer, Postgres and MongoDB were affected (`GroupByShards`).
  - Now the transformers run as a pipeline, in registration order: each one receives the payload the previous one returned.
  - With a single transformer, or none, nothing changes.
  - The Testing store adapter still ignores transformers, as before.

### Infrastructure

- **CI (`dotnet-tests.yml`, `dotnet-version-deployment.yml`) uses .NET SDK `10.0.x`.**
- **Version and NuGet workflow (`dotnet-version-deployment.yml`) fixed and hardened.** Its first run after the .NET 10 merge failed at checkout: the `CI_PAT` secret it used had expired.
  - Checkout and the version push use the built-in `GITHUB_TOKEN` (`contents: write`). No personal token is needed.
  - A major increment now resets minor and patch (`4.0.26` → `5.0.0`), and a minor increment resets patch (`4.0.26` → `4.1.0`), as with the move to 4.0. Before, a major increment gave `5.0.26`.
  - **A major (or minor) increment is now requested on purpose, for one release only.** `<VersionIncrement>` in `Directory.Build.props`, next to `<Version>`, says what the next release increments: `patch` (the default), `minor` or `major`. Set it in the PR that needs it.
    - After incrementing, the workflow resets it to `patch` in the same `[skip ci] Increment Version` commit, so a major increment is never left over for the next release.
    - This release sets it to `major`, which makes it 5.0.0.
    - A commit message starting with `[MINOR]` (with squash merges, the PR title) still turns a patch into a minor increment for that release.
    - The `[MAJOR]` commit prefix is no longer honoured, so a copied PR title cannot cause a major release. The run logs a warning instead.
  - Manual runs (`workflow_dispatch`) take an `increment` input and a `dry_run` input.
    - `increment` defaults to `setting`, which uses `<VersionIncrement>`. `patch`, `minor` or `major` override it for that run and leave the setting unchanged.
    - A dry run builds the packages and checks the NuGet key, but publishes, commits and tags nothing.
  - The version is committed and tagged only after the packages are pushed. A failed run leaves `main` unchanged, and re-running it publishes the same version. Before, the version was committed first, so a failed publish still consumed a version number.
  - A new step checks `NUGET_API_KEY` with NuGet.org before publishing, and fails with a clear message when the key is rejected. NuGet.org keys expire after at most 365 days.
  - The commit message reaches the script through an environment variable, not `${{ }}` interpolation, so it cannot inject shell commands.
  - Runs are serialised, so two quick merges cannot compute the same version.
- **LocalStack is pinned to `localstack/localstack:3.8`** in CI and in the `docker/localstack` and `docker/kafka-connect-loaclstack` compose files. `latest` now needs a `LOCALSTACK_AUTH_TOKEN`: without one it exits with code 55 ("License activation failed"). In CI the service container then fails to start, and the job fails before running any test. 3.8 is the community image the sink tests were verified against.
- **Integration tests no longer exhaust Linux inotify instances.** Tests build hosts and configurations and never dispose them. Every JSON file loaded with reload-on-change keeps a `FileSystemWatcher`, which on Linux holds an inotify instance. GitHub runners allow 128 per user, and the Postgres suite failed with "The configured user limit (128) on the number of inotify instances has been reached". macOS doesn't use inotify, so this never showed locally.
  - `StoreAdapterHelper.GetConnectionString` reads `appsettings.json` without reload-on-change.
  - A module initializer in the integration test assembly sets `DOTNET_USE_POLLING_FILE_WATCHER=true`, so the remaining watchers poll instead.
- **Local and CI Postgres use `postgres:latest` (currently PostgreSQL 19).**
  - Postgres 18 and later store data in `/var/lib/postgresql/<major>/docker` and refuse to start with a volume mounted at the old `/var/lib/postgresql/data` path. The local compose file now mounts the volume at `/var/lib/postgresql`.
  - If you have an old local volume, recreate it with `docker compose down -v` in `docker/DBs`.
- **Benchmark Dockerfile** uses the `10.0` runtime and SDK images and copies `Directory.Packages.props`.
- **Testcontainers 4.17 API changes in integration tests:** the image is now passed to the `ContainerBuilder` constructor, and `UntilPortIsAvailable` became `UntilInternalTcpPortIsAvailable`.
- **OpenTelemetry SqlClient instrumentation 1.21:** the removed `SetDbStatementFor*` options were dropped. Sanitized statement text is recorded by default.
- **Integration tests no longer leak an `ActivityListener`:** the AWS and Kafka `SinkMessages_WithTelemetry_Succeed` tests now dispose it. The leaked listener kept EvDb's trace sources sampled for the rest of the run, so in a full run the `Stream_Outbox_Succeed` OTel tests stored EvDb's own trace context and failed. CI never showed this because it doesn't run the sink tests.
- **Stress tests now run alone, as intended:** they used `[Collection("Stress")]`, which doesn't match the `"stress"` collection definition (`DisableParallelization = true`) because xUnit compares names case-sensitively, so they ran in parallel with everything else. In a full run, `SqlServerStressTests.StreamFactory_Stress_Succeed` grew from 5 s to past its 30 s timeout. Teardown then dropped its tables while its workers were still running (`Invalid object name ..._events`).
- **OTel tests are robust to other listeners in the process:** `ActivitySource.AddActivityListener` is process-wide.
  - `Stream_Outbox_Succeed` now checks that the stored telemetry context belongs to the test's trace (same trace id), instead of comparing the whole context. When anything listens to EvDb's sources, the stored span is EvDb's own child span, and that is correct too.
  - The AWS and Kafka `SinkMessages_WithTelemetry_Succeed` tests record only activities in their own trace, or linked to it (`OtelTestHelpers.BelongsToTrace`). Sink publish activities reach the producer's trace through a link.
- **New SqlServer and Postgres transaction tests:**
  - `Stream_Store_Is_Atomic_When_Outbox_Fails`: an outbox transformer that throws must roll back the events.
  - `Stream_Store_In_TimedOut_Tx_Fails_Fast`: a save inside a timed-out caller transaction must fail within seconds.
  - Both failed before the fixes above.
  - The test helpers `ChooseStoreAdapter` and `CreateFactory` accept outbox transformers.
- **Known local issue:** `mongo:8` doesn't start on Docker Desktop VMs running Linux kernel 6.19 through 7.0.13 (MongoDB SERVER-121912). Update Docker Desktop to get a newer kernel. CI is not affected.

### Verified

| Suite | net8.0 (before) | net10.0 (after) |
| --- | --- | --- |
| Unit tests | 38 passed, 4 skipped | 45 passed, 4 skipped (adds 5 equality tests and 2 outbox transformer tests) |
| Source generator tests | 5 passed | 5 passed (Debug and Release, snapshots unchanged) |
| Integration: Postgres / SqlServer / MongoDB | 29 / 29 / 28 passed | 29 / 29 / 28 passed |
| Integration: `:stress` and `:otel` (all three DBs) | not run | 9 passed |
| Integration on PostgreSQL 19 (`postgres:latest`) | not run | 32 passed (compose with volume, and CI-style) |
| With Microsoft.Extensions 11.0.0 + Npgsql 11.0.0 | — | unit 43 passed; integration 95 passed (all DBs, incl. stress and otel) |
| With SqlClient 7.1.2 and 8.0.0 | — | SqlServer 32 passed with each (incl. stress and otel) |
| Build with SDK 11.0.100 (no `global.json`) | — | 0 errors; unit and generator tests pass |
| Known vulnerabilities (including transitive packages) | 1 moderate | none |
| Whole solution, 3 consecutive full runs (all DBs, sinks, stress and OTel in one run, hang guard 5 min) | `main`: OTel and stress failed every run; "connection is broken" in 1 of 5 | each run: generator 5, unit 43 (4 skipped), integration 155 passed (1 skipped); 0 failed, no hang |
