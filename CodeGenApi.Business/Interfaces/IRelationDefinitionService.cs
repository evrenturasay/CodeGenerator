using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface IRelationDefinitionService
{
    Task<IReadOnlyList<RelationDefinitionDto>> GetByProjectIdAsync(int projectId);

    Task<RelationDefinitionDto> CreateAsync(int projectId, CreateRelationDefinitionRequest request);

    Task DeleteAsync(int id);
}
