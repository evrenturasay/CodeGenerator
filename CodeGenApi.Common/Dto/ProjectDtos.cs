namespace CodeGenApi.Common.Dto;

/// <param name="DatabaseName">Üretilen projenin varsayılan veritabanı adı (örn. "eticaret_db").</param>
/// <param name="PropertyCount">Projedeki tüm varlıkların toplam alan sayısı.</param>
/// <param name="RelationCount">Projedeki ilişki sayısı.</param>
/// <param name="EmptyEntityCount">Hiç alanı olmayan varlık sayısı (hazırlık kontrolü için).</param>
public record ProjectDto(
    int Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    int EntityCount,
    string DatabaseName,
    int PropertyCount,
    int RelationCount,
    int EmptyEntityCount);

public record CreateProjectRequest(string Name, string? Description);

public record UpdateProjectRequest(string Name, string? Description);
