namespace EvDb.Core;

/// <summary>
/// Supplies the headers stamped on every event appended to a stream.
/// Register one in the service collection; the generated stream factories pick it up.
/// Called once per appended event, under the stream's append lock: keep it fast and side-effect free.
/// Throwing rejects the append.
/// </summary>
public interface IEvDbEventHeadersProvider
{
    /// <summary>
    /// The headers for an event about to be appended to <paramref name="stream"/>.
    /// </summary>
    EvDbEventHeaders GetHeaders(EvDbStreamAddress stream);
}
