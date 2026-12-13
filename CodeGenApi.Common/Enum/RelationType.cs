namespace CodeGenApi.Common.Enum;

/// <summary>
/// İki varlık arasında kurulabilecek ilişki tipleri.
/// </summary>
public enum RelationType
{
    /// <summary>Bire-çok: Principal "bir", Dependent "çok" taraftır; yabancı anahtar Dependent'a eklenir.</summary>
    OneToMany,

    /// <summary>Bire-bir: yabancı anahtar Dependent'a eklenir ve benzersizdir.</summary>
    OneToOne,

    /// <summary>Çoka-çok: iki tarafta da koleksiyon bulunur; bağlantı ara tabloda tutulur.</summary>
    ManyToMany
}
