//HintName: EvDb.GeneratorTests.Views.Count/View.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests.Views.Count;
using Microsoft.Extensions.Logging;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

partial class View: EvDbViewBase
{ 
    public View(
        EvDbStreamAddress address,
        IEvDbStorageSnapshotAdapter storageAdapter, 
        TimeProvider? timeProvider,
        ILogger logger,
        JsonSerializerOptions? options):
                base (
                    address, 
                    storageAdapter, 
                    timeProvider, 
                    logger,
                    options)
    {
    }

    public View(
        EvDbStreamAddress address,
        IEvDbStorageSnapshotAdapter storageAdapter, 
        TimeProvider? timeProvider,
        ILogger logger,
        EvDbStoredSnapshotResult snapshot, 
        JsonSerializerOptions? options):
            base (
                address,
                storageAdapter,
                timeProvider,
                logger,
                snapshot,
                options)
    {
    }

    public View(
        EvDbStreamAddress address,
        IEvDbTypedStorageSnapshotAdapter typedStorageAdapter, 
        TimeProvider? timeProvider,
        ILogger logger,
        JsonSerializerOptions? options):
                base (
                    address, 
                    typedStorageAdapter, 
                    timeProvider, 
                    logger,
                    options)
    {
    }

    public View(
        EvDbStreamAddress address,
        IEvDbTypedStorageSnapshotAdapter typedStorageAdapter, 
        TimeProvider? timeProvider,
        ILogger logger,
        EvDbStoredSnapshotResult<int> snapshot, 
        JsonSerializerOptions? options):
            base (
                address,
                typedStorageAdapter,
                timeProvider,
                logger,
                snapshot,
                options)
    {
    }
}
