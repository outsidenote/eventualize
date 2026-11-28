//HintName: EvDb.GeneratorTests.Views.Count/Views/Factories/ViewFactory.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests.Views.Count;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

internal partial class ViewFactory: IEvDbViewFactory
{ 
    private readonly IEvDbTypedStorageSnapshotAdapter? _typedStorageAdapter;                        
    private readonly IEvDbStorageSnapshotAdapter? _storageAdapter;                        
    private readonly ILogger _logger;
         
    
    /// <summary>
    /// Using `IServiceProvider` in order to have either a specific store provider or the default one.
    /// </summary>
    public ViewFactory(
                    IServiceProvider serviceProvider,
                    ILogger<View> logger)
    {
       _typedStorageAdapter = serviceProvider.GetKeyedService<IEvDbTypedStorageSnapshotAdapter>("tests:generator:Count");
       if(_typedStorageAdapter == null)
       {
            _storageAdapter = 
                serviceProvider.GetKeyedService<IEvDbStorageSnapshotAdapter>("tests:generator:Count") ??
                serviceProvider.GetRequiredKeyedService<IEvDbStorageSnapshotAdapter>("tests:generator");
        }
        _logger = logger;
    } 

    string IEvDbViewFactory.ViewName { get; } = "count";

    IEvDbViewStore IEvDbViewFactory.CreateEmpty(
                            EvDbStreamAddress address, 
                            JsonSerializerOptions? options, 
                            TimeProvider? timeProvider) 
    {
        if(_typedStorageAdapter != null)
        {
            return new View(
                                address, 
                                _typedStorageAdapter, 
                                timeProvider ?? TimeProvider.System, 
                                _logger, 
                                options);
        }
        return new View(
                                address, 
                                _storageAdapter!, 
                                timeProvider ?? TimeProvider.System, 
                                _logger, 
                                options);
                        }

    async Task<IEvDbViewStore> IEvDbViewFactory.GetAsync(
                            EvDbViewAddress viewAddress,
                            JsonSerializerOptions? options,
                            TimeProvider? timeProvider,
                            CancellationToken cancellationToken)
    {
        if(_typedStorageAdapter != null && _typedStorageAdapter.CanHandle<int>(viewAddress))
        {
            EvDbStoredSnapshotResultBase snapData = await  _typedStorageAdapter.GetSnapshotAsync(viewAddress, cancellationToken);
          
            if(snapData == EvDbStoredSnapshotResultBase.None)
            {
                return new View(
                            viewAddress,
                            _typedStorageAdapter, 
                            timeProvider ?? TimeProvider.System, 
                            _logger, 
                            options);
            }

            var typedSnapshot = (EvDbStoredSnapshotResult<int>)snapData;
            
            return new View(
                            viewAddress,
                            _typedStorageAdapter, 
                            timeProvider ?? TimeProvider.System, 
                            _logger, 
                            typedSnapshot,
                            options);
        }                    
        EvDbStoredSnapshotResult snapshot = await _storageAdapter!.GetSnapshotAsync(viewAddress, cancellationToken);
        return new View(
                            viewAddress,
                            _storageAdapter, 
                            timeProvider ?? TimeProvider.System, 
                            _logger, 
                            snapshot,
                            options);
    }
}
