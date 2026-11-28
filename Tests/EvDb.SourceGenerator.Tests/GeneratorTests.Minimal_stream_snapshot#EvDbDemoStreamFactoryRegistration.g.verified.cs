//HintName: EvDb.GeneratorTests/DI/EvDbDemoStreamFactoryRegistration.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace Microsoft.Extensions.DependencyInjection;
using EvDb.GeneratorTests;
using EvDb.Core.Internals;
using EvDb.Core.Store.Internals;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

public static class EvDbDemoStreamFactoryRegistration 
{ 
    public static EvDbDemoStreamFactorySnapshotEntry AddDemoStreamFactory(
        this EvDbRegistrationEntry instance,
        Action<EvDbStreamStoreRegistrationContext> registrationAction,
        EvDbStorageContext? context = null)
    { 
        IEvDbRegistrationEntry entry = instance;
        IEvDbServiceCollectionWrapper svcWrp = instance;
        IServiceCollection services = svcWrp.Services;
        services.AddEvDbDemoStreamViewsFactories();

        services.AddKeyedSingleton<IEvDbViewFactory,EvDb.GeneratorTests.Views.Count.ViewFactory>("tests:generator:Count");


        services.AddSingleton<IEvDbDemoStreamFactory,DemoStreamFactory>();     
    
        var storageContext = new EvDbStreamStoreRegistrationContext(context,
            "tests:generator",
            services);

        registrationAction(storageContext);
        IEvDbRegistrationContext storageContext_ = storageContext;
        var viewContext = new EvDbDemoStreamFactorySnapshotEntry(
                                storageContext_.Context, 
                                storageContext_.Address,
                                services);
        return viewContext;
    }

    internal static IServiceCollection AddEvDbDemoStreamViewsFactories(
                                            this IServiceCollection services)
    {
        services.AddKeyedSingleton<IEvDbViewFactory, EvDb.GeneratorTests.Views.Count.ViewFactory>("tests:generator:Count");

        return services;
    }
                    

    /// <summary>
    /// Register the defaults snapshot store provider for the snapshot snapshot.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="registrationAction">The registration action.</param>
    /// <param name="context">The context can differentiate the naming of the table/collection prefix</param>
    /// <returns></returns>
    public static EvDbDemoStreamFactorySnapshotEntryFor DefaultSnapshotConfiguration(
        this EvDbDemoStreamFactorySnapshotEntry source,
        Action<EvDbSnapshotStoreRegistrationContext> registrationAction,
        EvDbStorageContext? context = null)
    {
        IEvDbRegistrationContext entry = source;         
        IEvDbServiceCollectionWrapper svcWrp = source;                    
        var viewAdress = new EvDbViewBasicAddress(entry.Address, string.Empty);
        var ctx = new EvDbSnapshotStoreRegistrationContext(
            context ?? entry.Context,
            viewAdress,
            svcWrp.Services);

        registrationAction(ctx);

        return new EvDbDemoStreamFactorySnapshotEntryFor(source);
    }

        /// <summary>
        /// Register a snapshot store provider for `Count` view
        /// </summary>
        /// <param name="entry"></param>
        /// <param name="registrationAction">The registration action.</param>
        /// <param name="context">The context can differentiate the naming of the table/collection prefix</param>                      
        /// <returns></returns>
        public static EvDbDemoStreamFactorySnapshotEntryFor ForCount(
            this EvDbDemoStreamFactorySnapshotEntry entry,
            Action<EvDbSnapshotStoreRegistrationContext> registrationAction,
            EvDbStorageContext? context = null)
        {
            EvDbDemoStreamFactorySnapshotEntryFor e = new EvDbDemoStreamFactorySnapshotEntryFor(entry);
            return e.ForCount(registrationAction, context);
        }


        /// <summary>
        /// Register a snapshot store provider for `Count` view
        /// </summary>
        /// <param name="source"></param>
        /// <param name="registrationAction">The registration action.</param>
        /// <param name="context">The context can differentiate the naming of the table/collection prefix</param>                      
        /// <returns></returns>
        public static EvDbDemoStreamFactorySnapshotEntryFor ForCount(
            this EvDbDemoStreamFactorySnapshotEntryFor source,
            Action<EvDbSnapshotStoreRegistrationContext> registrationAction,
            EvDbStorageContext? context = null)
        {
            IEvDbRegistrationContext entry = source;
            IEvDbServiceCollectionWrapper svcWrp = source;
            var viewAdress = new EvDbViewBasicAddress(entry.Address, "Count");
            var ctx = new EvDbSnapshotStoreRegistrationContext(
                context ?? entry.Context,
                viewAdress,
                svcWrp.Services);

            registrationAction(ctx);

            return source;
        }

}
