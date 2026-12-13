using CodeGenApi.Business.Model;
using CodeGenApi.Common.Enum;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

public class CSharpTypeMapper : ICSharpTypeMapper
{
    public string Map(PropertyModel property)
    {
        var type = property.DataType switch
        {
            PropertyDataType.String => "string",
            PropertyDataType.Int => "int",
            PropertyDataType.Long => "long",
            PropertyDataType.Decimal => "decimal",
            PropertyDataType.Bool => "bool",
            PropertyDataType.DateTime => "DateTime",
            PropertyDataType.Guid => "Guid",
            _ => throw new ArgumentOutOfRangeException(nameof(property), property.DataType, "Unknown data type.")
        };

        // Zorunlu olmayan alanlar boş (null) bırakılabilir.
        return property.IsRequired ? type : type + "?";
    }
}
