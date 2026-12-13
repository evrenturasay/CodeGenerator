using System.ComponentModel.DataAnnotations;
using CodeGenApi.Common.Enum;

namespace CodeGenApi.Common.Model;

/// <summary>
/// İki varlık arasındaki ilişki (bire-çok, bire-bir veya çoka-çok).
/// Bire-çok ve bire-birde yabancı anahtar Dependent tarafa eklenir; çoka-çokta ara tablo oluşturulur.
/// </summary>
public class RELATION_DEFINITION
{
    [Key]
    public int ID { get; set; }

    public int PROJECTID { get; set; }

    public RelationType RELATIONTYPE { get; set; } = RelationType.OneToMany;

    public PROJECT? PROJECT { get; set; }

    public int PRINCIPALENTITYID { get; set; }

    public ENTITY_DEFINITION? PRINCIPALENTITY { get; set; }

    public int DEPENDENTENTITYID { get; set; }

    public ENTITY_DEFINITION? DEPENDENTENTITY { get; set; }
}
