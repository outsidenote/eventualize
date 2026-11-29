# Changelog

All notable changes to EvDb are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Breaking

- **Target framework is now `net10.0` (was `net8.0`).** .NET 8 and .NET 9 reached end of support on 2026-11-10.
  Applications on .NET 10 or .NET 11 can consume the packages; applications still on .NET 8 cannot.
- **Building the repo requires the .NET 10 SDK or later.** C# `LangVersion` is 14.0.
- **The source generator is compiled against Roslyn 5.0**, so it needs a compiler from the .NET 10 SDK or later.
  With an older compiler it is not loaded; you get warning CS9057 and missing generated types.

### Changed

- **All NuGet dependencies were upgraded to their latest compatible versions**, and versions are now managed in one place:
  [`Directory.Packages.props`](Directory.Packages.props) (NuGet Central Package Management, with transitive pinning).
  - Projects reference packages without a `Version` attribute.
  - Every package, direct or transitive, resolves to exactly one version across the repo.
- **Dependency versions are published as ranges `[tested, nextMajor)`**, for example `OpenTelemetry.Api [1.21.0, 2.0.0)`.
  - Consumers can move to any newer minor or patch release of a dependency without NuGet downgrade or conflict errors.
  - A breaking major version stays out.
  - Our own build still resolves exactly the tested version, because NuGet picks the lowest version in a range.
  - 0.x packages are capped at the next minor.
- **Version policy (see the header of `Directory.Packages.props`):**
  - `Microsoft.Extensions.*` and the other .NET platform packages track the latest `10.0.x` servicing release.
  - Npgsql follows the same major as .NET (10.x).
  - `Microsoft.Data.SqlClient` stays on 6.x, the version EF Core 10 is built against.
  - Roslyn stays on 5.0.
- **Notable upgrades:**
  - Generator.Equals 3.2.1 → 4.1.0
  - OpenTelemetry 1.12 → 1.21 (fixes a moderate advisory in `OpenTelemetry.Api` 1.12.0)
  - Testcontainers 4.17
  - Npgsql 10
  - MongoDB.Driver 3.14
  - AWS SDK 4.1
  - Confluent.Kafka 2.16
  - Roslyn 4.11 → 5.0
- **Generator.Equals v4 compatibility:** properties that its new GE001 warning flags are now marked `[DefaultEquality]`.
  - This does not change equality semantics: the generated code is byte-for-byte identical with or without the attribute, and v3 and v4 compare the same members for all 15 types.
  - Affected properties:
    - `EvDbEvent.Payload`, `EvDbEvent.TelemetryContext`
    - `EvDbMessage.Payload`, `EvDbMessage.TelemetryContext`
    - `EvDbStoredSnapshotData.State`, `EvDbStoredSnapshotResult.State`
    - `EvDbAdminQueryTemplates.CreateEnvironment`
  - Known: `byte[] State` and `string[] CreateEnvironment` compare by reference. Switching them to `[OrderedEquality]` (compare contents) is under consideration.

### Removed

- **Package references that are now built into .NET 10 or the SDK, or were unused:**
  - `Microsoft.SourceLink.GitHub` (SourceLink is built into the SDK)
  - `System.Linq.Async` (`System.Linq.AsyncEnumerable` is part of the .NET 10 BCL)
  - `System.Text.Json` (in the shared framework)
  - `System.Threading.Tasks.Dataflow` (in the shared framework)
  - `Microsoft.Extensions.Caching.Memory`, from the web API test hosts
  - `System.Data.SqlClient`, which was unused
- **Dead internal source-generator helpers** `ToSyntaxNode` and `ToType(Compilation)`. They triggered analyzer warning RS1039.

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

### Infrastructure

- **CI (`dotnet-tests.yml`, `dotnet-version-deployment.yml`) uses .NET SDK `10.0.x`.**
- **Local and CI Postgres use `postgres:latest` (currently PostgreSQL 19).**
  - Postgres 18 and later store data in `/var/lib/postgresql/<major>/docker` and refuse to start with a volume mounted at the old `/var/lib/postgresql/data` path. The local compose file now mounts the volume at `/var/lib/postgresql`.
  - If you have an old local volume, recreate it with `docker compose down -v` in `docker/DBs`.
- **Benchmark Dockerfile** uses the `10.0` runtime and SDK images and copies `Directory.Packages.props`.
- **Testcontainers 4.17 API changes in integration tests:** the image is now passed to the `ContainerBuilder` constructor, and `UntilPortIsAvailable` became `UntilInternalTcpPortIsAvailable`.
- **OpenTelemetry SqlClient instrumentation 1.21:** the removed `SetDbStatementFor*` options were dropped. Sanitized statement text is recorded by default.
- **Known local issue:** `mongo:8` doesn't start on Docker Desktop VMs running Linux kernel 6.19 through 7.0.13 (MongoDB SERVER-121912). Update Docker Desktop to get a newer kernel. CI is not affected.

### Verified

| Suite | net8.0 (before) | net10.0 (after) |
|---|---|---|
| Unit tests | 38 passed, 4 skipped | 38 passed, 4 skipped |
| Source generator tests | 5 passed | 5 passed (Debug and Release, snapshots unchanged) |
| Integration: Postgres / SqlServer / MongoDB | 29 / 29 / 28 passed | 29 / 29 / 28 passed |
| Integration: `:stress` and `:otel` (all three DBs) | not run | 9 passed |
| Integration on PostgreSQL 19 (`postgres:latest`) | not run | 32 passed (compose with volume, and CI-style) |
| Known vulnerabilities (including transitive packages) | 1 moderate | none |
