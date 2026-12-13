using CodeGenApi.Business.Model;
using CodeGenApi.Common.Enum;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

/// <summary>
/// C# tiplerini Npgsql'in EF Core ile kullandığı PostgreSQL tiplerine eşler.
/// </summary>
public class PostgresTypeMapper : ISqlTypeMapper
{
    public string Map(PropertyModel property)
    {
        return property.DataType switch
        {
            PropertyDataType.String => property.MaxLength is { } length ? $"character varying({length})" : "text",
            PropertyDataType.Int => "integer",
            PropertyDataType.Long => "bigint",
            PropertyDataType.Decimal => "numeric",
            PropertyDataType.Bool => "boolean",
            PropertyDataType.DateTime => "timestamp without time zone",
            PropertyDataType.Guid => "uuid",
            _ => throw new ArgumentOutOfRangeException(nameof(property), property.DataType, "Unknown data type.")
        };
    }
}
