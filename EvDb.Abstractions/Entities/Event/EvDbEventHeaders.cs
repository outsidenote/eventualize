using System.Collections.Immutable;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;

namespace EvDb.Core;

/// <summary>
/// Application-defined string headers stamped on an event when it is appended
/// (for example a tenant, feature flags or a correlation id).
/// Keys are ordinal and case-sensitive; they are kept sorted so the JSON form is stable.
/// <c>default</c> is the same as <see cref="Empty"/>.
/// </summary>
[DebuggerDisplay("{ToJson()}")]
public readonly struct EvDbEventHeaders : IEquatable<EvDbEventHeaders>
{
    private readonly ImmutableSortedDictionary<string, string>? _values;

    private EvDbEventHeaders(ImmutableSortedDictionary<string, string> values)
    {
        _values = values;
    }

    /// <summary>
    /// No headers.
    /// </summary>
    public static readonly EvDbEventHeaders Empty = default;

    private ImmutableSortedDictionary<string, string> Values =>
        _values ?? ImmutableSortedDictionary.Create<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// True when there are no headers.
    /// </summary>
    public bool IsEmpty => _values is null || _values.Count == 0;

    /// <summary>
    /// Header names in ordinal order.
    /// </summary>
    public IEnumerable<string> Keys => Values.Keys;

    /// <summary>
    /// The value of a header; throws <see cref="KeyNotFoundException"/> when missing.
    /// </summary>
    public string this[string key] => Values[key];

    /// <summary>
    /// Read a header.
    /// </summary>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out string value) =>
        Values.TryGetValue(key, out value);

    /// <summary>
    /// A copy with the header set (added or replaced).
    /// </summary>
    public EvDbEventHeaders With(string key, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentNullException.ThrowIfNull(value);
        return new EvDbEventHeaders(Values.SetItem(key, value));
    }

    /// <summary>
    /// JSON object of string values with keys in ordinal order, or <c>null</c> when empty.
    /// </summary>
    public string? ToJson()
    {
        if (IsEmpty)
            return null;
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            foreach (var (key, value) in Values)
                writer.WriteString(key, value);
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>
    /// Parse the form written by <see cref="ToJson"/>. <c>null</c> or empty text is <see cref="Empty"/>.
    /// </summary>
    /// <exception cref="JsonException">The text is not a JSON object of string values.</exception>
    public static EvDbEventHeaders FromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Empty;
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind == JsonValueKind.Null)
            return Empty;
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
            throw new JsonException("Event headers must be a JSON object.");
        var builder = ImmutableSortedDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
        foreach (var property in doc.RootElement.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.String)
                throw new JsonException($"Event header '{property.Name}' must be a JSON string.");
            builder[property.Name] = property.Value.GetString()!;
        }
        return builder.Count == 0 ? Empty : new EvDbEventHeaders(builder.ToImmutable());
    }

    /// <inheritdoc />
    public bool Equals(EvDbEventHeaders other)
    {
        if (IsEmpty || other.IsEmpty)
            return IsEmpty && other.IsEmpty;
        var mine = _values!;
        var theirs = other._values!;
        if (mine.Count != theirs.Count)
            return false;
        foreach (var (key, value) in mine)
        {
            if (!theirs.TryGetValue(key, out var v) || !string.Equals(value, v, StringComparison.Ordinal))
                return false;
        }
        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is EvDbEventHeaders other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        if (IsEmpty)
            return 0;
        var hash = new HashCode();
        foreach (var (key, value) in _values!)
        {
            hash.Add(key, StringComparer.Ordinal);
            hash.Add(value, StringComparer.Ordinal);
        }
        return hash.ToHashCode();
    }

    public static bool operator ==(EvDbEventHeaders left, EvDbEventHeaders right) => left.Equals(right);

    public static bool operator !=(EvDbEventHeaders left, EvDbEventHeaders right) => !left.Equals(right);

    /// <inheritdoc />
    public override string ToString() => ToJson() ?? "{}";
}
