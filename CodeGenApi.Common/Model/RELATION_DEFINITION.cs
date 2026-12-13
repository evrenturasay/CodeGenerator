using System.ComponentModel.DataAnnotations;

namespace CodeGenApi.Common.Model;

/// <summary>
/// İki varlık arasındaki bire-çok ilişki.
/// Principal "bir" taraf, Dependent "çok" taraftır; yabancı anahtar Dependent tarafa eklenir.
/// </summary>
public class RELATION_DEFINITION
{
    [Key]
    public int ID { get; set; }

    public int PROJECTID { get; set; }

    public PROJECT? PROJECT { get; set; }

    public int PRINCIPALENTITYID { get; set; }

    public ENTITY_DEFINITION? PRINCIPALENTITY { get; set; }

    public int DEPENDENTENTITYID { get; set; }

    public ENTITY_DEFINITION? DEPENDENTENTITY { get; set; }
}
