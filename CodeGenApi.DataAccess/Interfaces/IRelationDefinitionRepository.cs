using CodeGenApi.Common.Model;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// İlişki tanımlarına erişim. İlişkiler güncellenmez; yalnızca eklenir ve silinir.
/// </summary>
public interface IRelationDefinitionRepository
{
    /// <summary>Bir projenin ilişkilerini iki taraftaki varlıklarla birlikte getirir.</summary>
    Task<List<RELATION_DEFINITION>> GetByProjectIdAsync(int projectId);

    /// <summary>Bir varlığın Dependent taraf olduğu ilişkileri getirir (eklenen üye adlarını bulmak için).</summary>
    Task<List<RELATION_DEFINITION>> GetByDependentEntityIdAsync(int dependentEntityId);

    /// <summary>Bir varlığın Principal taraf olduğu ilişkileri getirir (eklenen üye adlarını bulmak için).</summary>
    Task<List<RELATION_DEFINITION>> GetByPrincipalEntityIdAsync(int principalEntityId);

    Task<RELATION_DEFINITION?> GetByIdAsync(int id);

    /// <summary>İki varlık arasındaki ilişkileri, yönüne bakmadan getirir.</summary>
    Task<List<RELATION_DEFINITION>> GetBetweenAsync(int firstEntityId, int secondEntityId);

    Task AddAsync(RELATION_DEFINITION relation);

    Task DeleteAsync(RELATION_DEFINITION relation);
}
