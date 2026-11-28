//HintName: EvDb.GeneratorTests/Event2.g.cs
#nullable enable
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS0105 // Using directive appeared previously in this namespace
#pragma warning disable CS0108 // hides inherited member.

using System.Collections.Immutable;
using System.Text.Json;
// ####################  GENERATED AT: {scrubbed} ####################
using EvDb.Core;
namespace EvDb.GeneratorTests;
#pragma warning disable SYSLIB1037 // Deserialization of init-only properties is currently not supported in source generation mode.

// ReSharper disable once UnusedType.Global

[System.CodeDom.Compiler.GeneratedCode("EvDb.SourceGenerator","{version}")]
[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]

partial record Event2: IEvDbPayload
{
    public static string PAYLOAD_TYPE => "event-2";
    [System.Text.Json.Serialization.JsonIgnore]
    string IEvDbPayload.PayloadType => PAYLOAD_TYPE;


} 
