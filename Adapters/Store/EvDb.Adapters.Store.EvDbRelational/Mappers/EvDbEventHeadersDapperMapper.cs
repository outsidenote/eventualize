using System.Data;

namespace EvDb.Core.Adapters;

/// <summary>
/// Maps <see cref="EvDbEventHeaders"/> to and from a nullable JSON text column.
/// </summary>
internal sealed class EvDbEventHeadersDapperMapper : Dapper.SqlMapper.TypeHandler<EvDbEventHeaders>
{
    private EvDbEventHeadersDapperMapper()
    {
    }

    internal static EvDbEventHeadersDapperMapper Default { get; } = new EvDbEventHeadersDapperMapper();

    /// <summary>
    /// Parse the JSON text from the database.
    /// </summary>
    /// <exception cref="DataException"></exception>
    public override EvDbEventHeaders Parse(object value)
    {
        return value switch
        {
            null or DBNull => EvDbEventHeaders.Empty,
            string json => EvDbEventHeaders.FromJson(json),
            _ => throw new DataException($"Cannot convert {value.GetType()} to EvDbEventHeaders")
        };
    }

    /// <summary>
    /// Write the headers as JSON text, or NULL when there are none.
    /// </summary>
    public override void SetValue(IDbDataParameter parameter, EvDbEventHeaders value)
    {
        parameter.DbType = DbType.String;
        parameter.Value = (object?)value.ToJson() ?? DBNull.Value;
    }
}
