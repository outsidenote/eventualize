//HintName: EvDb.GeneratorTests/IEvents.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests;

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]

partial interface IEvents: IEvDbEventTypes
{
	ValueTask<IEvDbEventMeta> AppendAsync(EvDb.GeneratorTests.Event1 payload, string? capturedBy = null);
	ValueTask<IEvDbEventMeta> AppendAsync(EvDb.GeneratorTests.Event2 payload, string? capturedBy = null);
}
