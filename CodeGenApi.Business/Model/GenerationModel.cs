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
    IReadOnlyList<EntityModel> Entities,
    IReadOnlyList<JoinTableModel> JoinTables);

/// <summary>Üretilecek bir entity sınıfı ve tablosu.</summary>
public record EntityModel(
    string Name,
    string PluralName,
    IReadOnlyList<PropertyModel> Properties,
    IReadOnlyList<ForeignKeyModel> ForeignKeys,
    IReadOnlyList<CollectionModel> Collections,
    IReadOnlyList<ReferenceModel> References,
    IReadOnlyList<ManyToManyNavigationModel> ManyToManyNavigations);

/// <summary>Kullanıcının tanımladığı bir alan.</summary>
public record PropertyModel(
    string Name,
    PropertyDataType DataType,
    bool IsRequired,
    int? MaxLength,
    bool IsUnique);

/// <summary>
/// Yabancı anahtarın bulunduğu varlığa eklenen anahtar (örn. CategoryId) ve navigation (örn. Category).
/// IsOneToOne ise anahtar benzersizdir ve karşı tarafta koleksiyon yerine tekil navigation bulunur.
/// </summary>
public record ForeignKeyModel(
    string PropertyName,
    string PrincipalEntityName,
    string PrincipalPluralName,
    bool IsOneToOne);

/// <summary>Bire-çokta "bir" taraftaki varlığa eklenen koleksiyon (örn. Category.Products).</summary>
public record CollectionModel(
    string DependentEntityName,
    string DependentPluralName);

/// <summary>Bire-birde yabancı anahtarı olmayan taraftaki tekil navigation (örn. User.Profile).</summary>
public record ReferenceModel(string DependentEntityName);

/// <summary>Çoka-çokta varlığa eklenen, karşı tarafın koleksiyonu (örn. Student.Courses).</summary>
public record ManyToManyNavigationModel(
    string TargetEntityName,
    string PropertyName);

/// <summary>
/// Çoka-çok ilişkinin ara tablosu (örn. StudentCourses: StudentId + CourseId).
/// Left tarafı ilişkinin Principal'ı, Right tarafı Dependent'ıdır.
/// </summary>
public record JoinTableModel(
    string TableName,
    string LeftEntityName,
    string LeftPluralName,
    string LeftKeyName,
    string LeftNavigationName,
    string RightEntityName,
    string RightPluralName,
    string RightKeyName,
    string RightNavigationName);
