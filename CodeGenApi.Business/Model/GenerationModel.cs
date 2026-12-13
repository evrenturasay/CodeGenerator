using CodeGenApi.Common.Enum;

namespace CodeGenApi.Business.Model;

/// <summary>
/// Kod üreticilerin kullandığı, veritabanından bağımsız proje modeli.
/// Üreticiler Common.Model sınıflarını değil bu modeli okur; böylece isimlendirme kuralları tek yerde uygulanır.
/// </summary>
public record GenerationModel(
    string ProjectName,
    string Namespace,
    string DatabaseName,
    IReadOnlyList<EntityModel> Entities);

/// <summary>Üretilecek bir entity sınıfı ve tablosu.</summary>
public record EntityModel(
    string Name,
    string PluralName,
    IReadOnlyList<PropertyModel> Properties,
    IReadOnlyList<ForeignKeyModel> ForeignKeys,
    IReadOnlyList<CollectionModel> Collections);

/// <summary>Kullanıcının tanımladığı bir alan.</summary>
public record PropertyModel(
    string Name,
    PropertyDataType DataType,
    bool IsRequired,
    int? MaxLength,
    bool IsUnique);

/// <summary>"Çok" taraftaki varlığa eklenen yabancı anahtar (örn. CategoryId) ve navigation (örn. Category).</summary>
public record ForeignKeyModel(
    string PropertyName,
    string PrincipalEntityName,
    string PrincipalPluralName);

/// <summary>"Bir" taraftaki varlığa eklenen koleksiyon (örn. Category.Products).</summary>
public record CollectionModel(
    string DependentEntityName,
    string DependentPluralName);
