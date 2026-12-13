using CodeGenApi.Common.Model;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// Varlık tanımlarına erişim. Yalnızca varlıklar için gereken işlemleri içerir.
/// </summary>
public interface IEntityDefinitionRepository
{
    /// <summary>Bir projenin varlıklarını alanlarıyla birlikte getirir (alan sayısı için).</summary>
    Task<List<ENTITY_DEFINITION>> GetByProjectIdAsync(int projectId);

    Task<ENTITY_DEFINITION?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(int projectId, string name, int? excludeId = null);

    Task AddAsync(ENTITY_DEFINITION entity);

    Task UpdateAsync(ENTITY_DEFINITION entity);

    Task DeleteAsync(ENTITY_DEFINITION entity);
}
