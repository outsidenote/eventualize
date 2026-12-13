
using System.Text.Json;

namespace EvDb.Core;

public interface IEvDbStreamConfig
{
    EvDbStreamTypeName StreamType { get; }

    JsonSerializerOptions? Options { get; }

    TimeProvider TimeProvider { get; }

    /// <summary>
    /// Supplies the headers stamped on appended events; <c>null</c> for none.
    /// </summary>
    IEvDbEventHeadersProvider? HeadersProvider => null;
}
