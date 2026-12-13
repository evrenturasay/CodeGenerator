using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync();

    Task<ProjectDto> GetByIdAsync(int id);

    Task<ProjectDto> CreateAsync(CreateProjectRequest request);

    Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request);

    Task DeleteAsync(int id);
}
