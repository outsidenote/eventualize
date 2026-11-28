//HintName: EvDb.GeneratorTests/DI/EvDbDemoStreamFactorySnapshotEntryFor.g.cs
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
using EvDb.Core.Internals;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

public readonly record struct EvDbDemoStreamFactorySnapshotEntryFor : IEvDbRegistrationContext
{
    private readonly IServiceCollection _services;
    private readonly EvDbStorageContext? _context;
    private readonly EvDbStreamTypeName _address;

    public EvDbDemoStreamFactorySnapshotEntryFor(
        EvDbStorageContext? context,
        EvDbStreamTypeName address,
        IServiceCollection services)
    {
        _services = services;
        _context = context;
        _address = address;
    }

	public EvDbDemoStreamFactorySnapshotEntryFor(IEvDbRegistrationContext context)
				: this(context.Context, context.Address, ((IEvDbServiceCollectionWrapper)context).Services)
	{
    }

    EvDbStorageContext? IEvDbRegistrationContext.Context => _context;
    EvDbStreamTypeName IEvDbRegistrationContext.Address => _address;
    IServiceCollection IEvDbServiceCollectionWrapper.Services => _services;
}
