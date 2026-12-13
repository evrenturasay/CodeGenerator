using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface IPropertyDefinitionService
{
    Task<IReadOnlyList<PropertyDefinitionDto>> GetByEntityIdAsync(int entityDefinitionId);

    Task<PropertyDefinitionDto> GetByIdAsync(int id);

    Task<PropertyDefinitionDto> CreateAsync(int entityDefinitionId, CreatePropertyDefinitionRequest request);

    Task<PropertyDefinitionDto> UpdateAsync(int id, UpdatePropertyDefinitionRequest request);

    Task DeleteAsync(int id);
}
