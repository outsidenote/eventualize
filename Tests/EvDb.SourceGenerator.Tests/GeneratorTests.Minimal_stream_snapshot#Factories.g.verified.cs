//HintName: EvDb.GeneratorTests/DemoStreamFactory/Factories.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

partial class DemoStreamFactory: EvDbStreamFactoryBase<IEvDbDemoStream>,
        IEvDbDemoStreamFactory
{
    #region Ctor
    
    public DemoStreamFactory(
            [FromKeyedServices("tests:generator")]IEvDbStorageStreamAdapter storageAdapter,                    
            [FromKeyedServices("tests:generator:Count")]IEvDbViewFactory factoryOfView0,
       
            ILogger<EvDbDemoStream> logger,
            TimeProvider? timeProvider = null,
            IEvDbEventHeadersProvider? headersProvider = null) : base(logger, storageAdapter, timeProvider, headersProvider)
    {
        ViewFactories = new IEvDbViewFactory[] 
        {
            factoryOfView0       
        };
    }
    
    #endregion // Ctor
                                         
    protected override IEvDbViewFactory[] ViewFactories { get; }

    #region StreamType

    public override EvDbStreamTypeName StreamType { get; } =  "tests:generator";

    #endregion // StreamType

    #region OnCreate

    protected override EvDbDemoStream OnCreate(
            string streamId,
            IImmutableList<IEvDbViewStore> views,
            long lastStoredEventOffset)
    {
        EvDbDemoStream stream =
            new(
                _logger,
                this,
                views,
                _storageAdapter,
                streamId,
                lastStoredEventOffset);

        return stream;
    }

    #endregion // OnCreate                    
}
