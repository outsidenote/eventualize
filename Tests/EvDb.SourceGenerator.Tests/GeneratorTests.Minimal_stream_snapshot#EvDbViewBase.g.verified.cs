//HintName: EvDb.GeneratorTests.Views.Count/EvDbViewBase.g.cs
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

public abstract class EvDbViewBase: 
    EvDbView<int>
{                                
    public const string ViewName = "count";

    #region Ctor

    protected EvDbViewBase(
        EvDbStreamAddress address,
        IEvDbStorageSnapshotAdapter storageAdapter,
        TimeProvider? timeProvider,
        ILogger logger,
        JsonSerializerOptions? options):
            base(new EvDbViewAddress(address, ViewName), 
            EvDbStoredSnapshotResult.Empty,
            storageAdapter, 
            timeProvider,
            logger,
            options)
    {
    }

    protected EvDbViewBase(
        EvDbStreamAddress address,
        IEvDbStorageSnapshotAdapter storageAdapter, 
        TimeProvider? timeProvider,
        ILogger logger,
        EvDbStoredSnapshotResult snapshot, 
        JsonSerializerOptions? options):
            base(
                new EvDbViewAddress(address, ViewName), 
                snapshot,
                storageAdapter,
                timeProvider,
                logger,
                options)
    {
    }

    protected EvDbViewBase(
        EvDbStreamAddress address,
        IEvDbTypedStorageSnapshotAdapter typedStorageAdapter,
        TimeProvider? timeProvider,
        ILogger logger,
        JsonSerializerOptions? options):
            base(new EvDbViewAddress(address, ViewName), 
            EvDbStoredSnapshotResult<int>.Empty,
            typedStorageAdapter, 
            timeProvider,
            logger,
            options)
    {
    }

    protected EvDbViewBase(
        EvDbStreamAddress address,
        IEvDbTypedStorageSnapshotAdapter typedStorageAdapter,
        TimeProvider? timeProvider,
        ILogger logger,
        EvDbStoredSnapshotResult<int> snapshot, 
        JsonSerializerOptions? options):
            base(
                new EvDbViewAddress(address, ViewName), 
                snapshot,
                typedStorageAdapter,
                timeProvider,
                logger,
                options)
    {
    }

    #endregion // Ctor

    #region OnApplyEvent

    protected sealed override void OnApplyEvent(EvDbEvent e)
    {
        IEvDbEventConverter c = e;
        switch (e.EventType)
        {
            case "event-1":
            {
                var payload = c.GetData<EvDb.GeneratorTests.Event1>(_options);
                State = Apply(State, payload, e);
                break;
            }
            case "event-2":
            {
                var payload = c.GetData<EvDb.GeneratorTests.Event2>(_options);
                State = Apply(State, payload, e);
                break;
            }
        
            default:
                throw new NotSupportedException(e.EventType);
        }
    }

    #endregion // OnApplyEvent

    #region Apply

    protected virtual int Apply(
            int state,
            EvDb.GeneratorTests.Event1 payload,
            IEvDbEventMeta meta) => state;
    protected virtual int Apply(
            int state,
            EvDb.GeneratorTests.Event2 payload,
            IEvDbEventMeta meta) => state;

    #endregion // Apply
}
