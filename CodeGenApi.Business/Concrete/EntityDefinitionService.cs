using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;

namespace CodeGenApi.Business.Concrete;

public class EntityDefinitionService : IEntityDefinitionService
{
    /// <summary>Üretilen kodda başka bir sınıfla çakışacağı için varlık adı olarak kullanılamayacak adlar.</summary>
    private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "AppDbContext", "Program", "Task", "Object", "String", "Guid", "DateTime", "Decimal",
        "Int32", "Int64", "Boolean", "Controller", "ControllerBase", "DbContext", "DbSet", "Route"
    };

    private readonly IEntityDefinitionRepository _entityRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IIdentifierValidator _identifierValidator;
    private readonly INamingConventionService _naming;

    public EntityDefinitionService(
        IEntityDefinitionRepository entityRepository,
        IProjectRepository projectRepository,
        IIdentifierValidator identifierValidator,
        INamingConventionService naming)
    {
        _entityRepository = entityRepository;
        _projectRepository = projectRepository;
        _identifierValidator = identifierValidator;
        _naming = naming;
    }

    public async Task<IReadOnlyList<EntityDefinitionDto>> GetByProjectIdAsync(int projectId)
    {
        await EnsureProjectExistsAsync(projectId);
        var entities = await _entityRepository.GetByProjectIdAsync(projectId);
        return entities.Select(ToDto).ToList();
    }

    public async Task<EntityDefinitionDto> GetByIdAsync(int id)
    {
        var entity = await GetExistingAsync(id);
        return ToDto(entity);
    }

    public async Task<EntityDefinitionDto> CreateAsync(int projectId, CreateEntityDefinitionRequest request)
    {
        await EnsureProjectExistsAsync(projectId);
        var name = await ValidateNameAsync(projectId, request.Name, excludeId: null);

        var entity = new ENTITY_DEFINITION { PROJECTID = projectId, NAME = name };

        await _entityRepository.AddAsync(entity);
        return ToDto(entity);
    }

    public async Task<EntityDefinitionDto> UpdateAsync(int id, UpdateEntityDefinitionRequest request)
    {
        var entity = await GetExistingAsync(id);
        entity.NAME = await ValidateNameAsync(entity.PROJECTID, request.Name, excludeId: id);

        await _entityRepository.UpdateAsync(entity);
        return ToDto(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetExistingAsync(id);
        await _entityRepository.DeleteAsync(entity);
    }

    private async Task<string> ValidateNameAsync(int projectId, string? rawName, int? excludeId)
    {
        var name = rawName?.Trim() ?? string.Empty;
        _identifierValidator.EnsureValid(name, "Entity name");
        name = _naming.ToPascalCase(name);

        if (ReservedNames.Contains(name))
        {
            throw new BusinessValidationException($"'{name}' is reserved in the generated code. Choose another entity name.");
        }

        if (await _entityRepository.NameExistsAsync(projectId, name, excludeId))
        {
            throw new ConflictException($"This project already has an entity named '{name}'.");
        }

        return name;
    }

    private async Task EnsureProjectExistsAsync(int projectId)
    {
        if (await _projectRepository.GetByIdAsync(projectId) is null)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }
    }

    private async Task<ENTITY_DEFINITION> GetExistingAsync(int id)
    {
        return await _entityRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Entity {id} was not found.");
    }

    private static EntityDefinitionDto ToDto(ENTITY_DEFINITION entity) =>
        new(entity.ID, entity.PROJECTID, entity.NAME, entity.PROPERTIES.Count);
}
