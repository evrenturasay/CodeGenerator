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
}
