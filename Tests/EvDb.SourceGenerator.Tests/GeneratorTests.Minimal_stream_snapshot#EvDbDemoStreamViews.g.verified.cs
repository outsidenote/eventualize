//HintName: EvDb.GeneratorTests/Views/EvDbDemoStreamViews.g.cs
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

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

public class EvDbDemoStreamViews
{ 
    private readonly IImmutableList<IEvDbViewStore> _views;
    private readonly IEvDbViewStore<int> _viewCount;

    public EvDbDemoStreamViews(IImmutableList<IEvDbViewStore> views)
    {
        _views = views;
        _viewCount = ((IEvDbViewStore<int>)_views[0]);

    }
    public int Count => _viewCount.State;
  

    /// <summary>
    /// Return an enumerable of the views metadata.
    /// ⚠ the returned structure is immutable, therefore it be fetched again when changed (each time you append an event).
    /// </summary>
    public IEnumerable<IEvDbView> ToMetadata()
    {
        yield return _viewCount;

        yield break;
    }

    /// <summary>
    /// Return a typed structure of the views metadata.
    /// ⚠ the returned structure is immutable, therefore it be fetched again when changed (each time you append an event).
    /// </summary>
    public ViewsMeta ToTypedMetadata() => new ViewsMeta(this);

    public sealed class ViewsMeta(EvDbDemoStreamViews _parent)
    {
        public IEvDbView Count => _parent._viewCount;

    }
}
