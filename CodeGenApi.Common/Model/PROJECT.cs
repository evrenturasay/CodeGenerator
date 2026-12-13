using System.ComponentModel.DataAnnotations;

namespace CodeGenApi.Common.Model;

/// <summary>
/// Kullanıcının oluşturduğu proje. Varlıkları ve ilişkileri bir arada tutar.
/// </summary>
public class PROJECT
{
    [Key]
    public int ID { get; set; }

    public string NAME { get; set; } = string.Empty;

    public string? DESCRIPTION { get; set; }

    public DateTime CREATEDAT { get; set; }

    public List<ENTITY_DEFINITION> ENTITIES { get; set; } = new();

    public List<RELATION_DEFINITION> RELATIONS { get; set; } = new();
}
