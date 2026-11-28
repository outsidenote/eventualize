//HintName: EvDb.GeneratorTests/Streams/EvDbDemoStream.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests;
using Microsoft.Extensions.Logging;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

public partial class EvDbDemoStream: 
        EvDbStream,
        EvDb.GeneratorTests.IEvents,
        IEvDbDemoStream
{ 
    #region Ctor

    public EvDbDemoStream(
        ILogger logger,
        IEvDbStreamConfig stramConfiguration,
        IImmutableList<IEvDbViewStore> views,
        IEvDbStorageStreamAdapter storageAdapter,
        string streamId,
        long lastStoredOffset) : 
            base(logger, stramConfiguration, views, storageAdapter, streamId, lastStoredOffset)
    {
        Views = new EvDbDemoStreamViews(views);
        
    }

    #endregion // Ctor

    protected override IEvDbOutboxProducer? OutboxProducer { get; } 

    public EvDbDemoStreamViews Views { get; }

    #region AppendAsync

    async ValueTask<IEvDbEventMeta> EvDb.GeneratorTests.IEvents.AppendAsync(
            EvDb.GeneratorTests.Event1 payload, 
            string? capturedBy)
    {
        IEvDbEventMeta meta = await AppendEventAsync(payload, capturedBy);
        return meta;
    }
    async ValueTask<IEvDbEventMeta> EvDb.GeneratorTests.IEvents.AppendAsync(
            EvDb.GeneratorTests.Event2 payload, 
            string? capturedBy)
    {
        IEvDbEventMeta meta = await AppendEventAsync(payload, capturedBy);
        return meta;
    }

    #endregion // AppendAsync
}
