using CodeGenApi.Common.Model;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// İlişki tanımlarına erişim. İlişkiler güncellenmez; yalnızca eklenir ve silinir.
/// </summary>
public interface IRelationDefinitionRepository
{
    /// <summary>Bir projenin ilişkilerini iki taraftaki varlıklarla birlikte getirir.</summary>
    Task<List<RELATION_DEFINITION>> GetByProjectIdAsync(int projectId);

    /// <summary>Bir varlığın "çok" taraf olduğu ilişkileri getirir (yabancı anahtar adlarını bulmak için).</summary>
    Task<List<RELATION_DEFINITION>> GetByDependentEntityIdAsync(int dependentEntityId);

    /// <summary>Bir varlığın "bir" taraf olduğu ilişkileri getirir (koleksiyon adlarını bulmak için).</summary>
    Task<List<RELATION_DEFINITION>> GetByPrincipalEntityIdAsync(int principalEntityId);

    Task<RELATION_DEFINITION?> GetByIdAsync(int id);

    Task<bool> ExistsAsync(int principalEntityId, int dependentEntityId);

    Task AddAsync(RELATION_DEFINITION relation);

    Task DeleteAsync(RELATION_DEFINITION relation);
}
