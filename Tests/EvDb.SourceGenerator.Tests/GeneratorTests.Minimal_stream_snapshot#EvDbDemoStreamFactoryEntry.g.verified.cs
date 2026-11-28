//HintName: EvDb.GeneratorTests/DI/EvDbDemoStreamFactoryEntry.g.cs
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

public readonly record struct EvDbDemoStreamFactoryEntry: IEvDbRegistrationEntry
{
    private readonly IServiceCollection _services;

    public EvDbDemoStreamFactoryEntry(IServiceCollection services)
    {
        _services = services;
    }

    internal EvDbDemoStreamFactoryEntry(EvDbRegistrationEntry parent)
                                                        : this(((IEvDbServiceCollectionWrapper)parent).Services)
    {
    }

    IServiceCollection IEvDbServiceCollectionWrapper.Services => _services;
}
