using CodeGenApi.Common.Model;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// Alan tanımlarına erişim. Yalnızca alanlar için gereken işlemleri içerir.
/// </summary>
public interface IPropertyDefinitionRepository
{
    Task<List<PROPERTY_DEFINITION>> GetByEntityIdAsync(int entityDefinitionId);

    Task<PROPERTY_DEFINITION?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(int entityDefinitionId, string name, int? excludeId = null);

    Task AddAsync(PROPERTY_DEFINITION property);

    Task UpdateAsync(PROPERTY_DEFINITION property);

    Task DeleteAsync(PROPERTY_DEFINITION property);
}
