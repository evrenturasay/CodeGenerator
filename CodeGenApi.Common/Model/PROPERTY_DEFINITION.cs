using System.ComponentModel.DataAnnotations;
using CodeGenApi.Common.Enum;

namespace CodeGenApi.Common.Model;

/// <summary>
/// Bir varlığın alanı (üretilecek koddaki kolon / property).
/// </summary>
public class PROPERTY_DEFINITION
{
    [Key]
    public int ID { get; set; }

    public int ENTITYDEFINITIONID { get; set; }

    public ENTITY_DEFINITION? ENTITYDEFINITION { get; set; }

    public string NAME { get; set; } = string.Empty;

    public PropertyDataType DATATYPE { get; set; }

    public bool ISREQUIRED { get; set; }

    public int? MAXLENGTH { get; set; }

    public bool ISUNIQUE { get; set; }
}
