using System.ComponentModel.DataAnnotations;

namespace CodeGenApi.Common.Model;

/// <summary>
/// Projedeki bir varlık (üretilecek koddaki tablo / entity sınıfı).
/// </summary>
public class ENTITY_DEFINITION
{
    [Key]
    public int ID { get; set; }

    public int PROJECTID { get; set; }

    public PROJECT? PROJECT { get; set; }

    public string NAME { get; set; } = string.Empty;

    public List<PROPERTY_DEFINITION> PROPERTIES { get; set; } = new();
}
