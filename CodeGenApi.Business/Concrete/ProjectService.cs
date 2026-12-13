using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;

namespace CodeGenApi.Business.Concrete;

public class ProjectService : IProjectService
{
    private const int NameMaxLength = 100;
    private const int DescriptionMaxLength = 500;

    private readonly IProjectRepository _projectRepository;
    private readonly INamingConventionService _naming;

    public ProjectService(IProjectRepository projectRepository, INamingConventionService naming)
    {
        _projectRepository = projectRepository;
        _naming = naming;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllAsync();
        return projects.Select(ToDto).ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(int id)
    {
        return ToDto(await GetWithDetailsAsync(id));
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request)
    {
        var (name, description) = Validate(request.Name, request.Description);

        if (await _projectRepository.NameExistsAsync(name))
        {
            throw new ConflictException($"A project named '{name}' already exists.");
        }

        var project = new PROJECT
        {
            NAME = name,
            DESCRIPTION = description,
            CREATEDAT = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project);
        return ToDto(project);
    }

    public async Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request)
    {
        var project = await GetExistingAsync(id);
        var (name, description) = Validate(request.Name, request.Description);

        if (await _projectRepository.NameExistsAsync(name, id))
        {
            throw new ConflictException($"A project named '{name}' already exists.");
        }

        project.NAME = name;
        project.DESCRIPTION = description;

        await _projectRepository.UpdateAsync(project);

        // İstatistikler (alan, ilişki sayısı) için güncel hali ayrıntılarıyla okunur.
        return ToDto(await GetWithDetailsAsync(id));
    }

    public async Task DeleteAsync(int id)
    {
        var project = await GetExistingAsync(id);
        await _projectRepository.DeleteAsync(project);
    }

    private async Task<PROJECT> GetExistingAsync(int id)
    {
        return await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Project {id} was not found.");
    }

    private async Task<PROJECT> GetWithDetailsAsync(int id)
    {
        return await _projectRepository.GetWithDetailsAsync(id)
            ?? throw new NotFoundException($"Project {id} was not found.");
    }

    private static (string Name, string? Description) Validate(string? name, string? description)
    {
        var trimmedName = name?.Trim() ?? string.Empty;
        var trimmedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

        if (trimmedName.Length == 0)
        {
            throw new BusinessValidationException("Project name is required.");
        }

        if (trimmedName.Length > NameMaxLength)
        {
            throw new BusinessValidationException($"Project name can be at most {NameMaxLength} characters.");
        }

        if (trimmedDescription?.Length > DescriptionMaxLength)
        {
            throw new BusinessValidationException($"Description can be at most {DescriptionMaxLength} characters.");
        }

        return (trimmedName, trimmedDescription);
    }

    private ProjectDto ToDto(PROJECT project) =>
        new(project.ID, project.NAME, project.DESCRIPTION, project.CREATEDAT, project.ENTITIES.Count,
            _naming.ToDatabaseName(project.NAME),
            project.ENTITIES.Sum(e => e.PROPERTIES.Count),
            project.RELATIONS.Count,
            project.ENTITIES.Count(e => e.PROPERTIES.Count == 0));
}
