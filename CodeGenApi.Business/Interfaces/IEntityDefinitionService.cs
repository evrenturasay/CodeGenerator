using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface IEntityDefinitionService
{
    Task<IReadOnlyList<EntityDefinitionDto>> GetByProjectIdAsync(int projectId);

    Task<EntityDefinitionDto> GetByIdAsync(int id);

    Task<EntityDefinitionDto> CreateAsync(int projectId, CreateEntityDefinitionRequest request);

    Task<EntityDefinitionDto> UpdateAsync(int id, UpdateEntityDefinitionRequest request);

    Task DeleteAsync(int id);
}
