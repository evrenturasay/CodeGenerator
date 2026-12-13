using CodeGenApi.Common.Enum;

namespace CodeGenApi.Business.Interfaces;

/// <summary>
/// Üretilen koddaki isimleri belirleyen kurallar.
/// </summary>
public interface INamingConventionService
{
    /// <summary>"Category" → "Categories", "Product" → "Products".</summary>
    string Pluralize(string name);

    /// <summary>İlk harfi büyük yapar: "product" → "Product".</summary>
    string ToPascalCase(string name);

    /// <summary>Proje adından geçerli bir C# namespace üretir: "E-Ticaret" → "ETicaret".</summary>
    string ToNamespace(string projectName);

    /// <summary>Proje adından veritabanı adı üretir: "E-Ticaret" → "eticaret_db".</summary>
    string ToDatabaseName(string projectName);

    /// <summary>Yabancı anahtar adı: "Category" → "CategoryId".</summary>
    string ToForeignKeyName(string principalEntityName);

    /// <summary>Çoka-çok ilişkinin ara tablo adı: Student + Course → "StudentCourses".</summary>
    string ToJoinTableName(string principalEntityName, string dependentEntityName);

    /// <summary>
    /// Bir ilişkinin, istenen taraftaki varlığa eklediği üye adları (yabancı anahtar, navigation, koleksiyon).
    /// Örn. bire-çok Category → Product: Category tarafı ["Products"], Product tarafı ["CategoryId", "Category"].
    /// </summary>
    IReadOnlyList<string> GetRelationMemberNames(
        RelationType relationType, string principalEntityName, string dependentEntityName, bool principalSide);
}
