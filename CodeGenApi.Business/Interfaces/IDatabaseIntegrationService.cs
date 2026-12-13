using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface IDatabaseIntegrationService
{
    Task<DatabaseOperationResult> TestConnectionAsync(DatabaseConnectionRequest request);

    /// <summary>Projenin üretilen şemasını hedef PostgreSQL veritabanına uygular.</summary>
    Task<DatabaseOperationResult> ApplySchemaAsync(int projectId, DatabaseConnectionRequest request);
}
