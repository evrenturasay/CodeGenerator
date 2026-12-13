namespace CodeGenApi.Common.Dto;

/// <param name="DatabaseName">Üretilen projenin varsayılan veritabanı adı (örn. "eticaret_db").</param>
public record ProjectDto(int Id, string Name, string? Description, DateTime CreatedAt, int EntityCount, string DatabaseName);

public record CreateProjectRequest(string Name, string? Description);

public record UpdateProjectRequest(string Name, string? Description);
