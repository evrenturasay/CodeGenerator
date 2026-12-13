using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;

namespace CodeGenApi.Business.Concrete;

public class RelationDefinitionService : IRelationDefinitionService
{
    private readonly IRelationDefinitionRepository _relationRepository;
    private readonly IEntityDefinitionRepository _entityRepository;
    private readonly IPropertyDefinitionRepository _propertyRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly INamingConventionService _naming;

    public RelationDefinitionService(
        IRelationDefinitionRepository relationRepository,
        IEntityDefinitionRepository entityRepository,
        IPropertyDefinitionRepository propertyRepository,
        IProjectRepository projectRepository,
        INamingConventionService naming)
    {
        _relationRepository = relationRepository;
        _entityRepository = entityRepository;
        _propertyRepository = propertyRepository;
        _projectRepository = projectRepository;
        _naming = naming;
    }

    public async Task<IReadOnlyList<RelationDefinitionDto>> GetByProjectIdAsync(int projectId)
    {
        await EnsureProjectExistsAsync(projectId);
        var relations = await _relationRepository.GetByProjectIdAsync(projectId);
        return relations.Select(ToDto).ToList();
    }

    public async Task<RelationDefinitionDto> CreateAsync(int projectId, CreateRelationDefinitionRequest request)
    {
        await EnsureProjectExistsAsync(projectId);

        var principal = await GetEntityInProjectAsync(request.PrincipalEntityId, projectId);
        var dependent = await GetEntityInProjectAsync(request.DependentEntityId, projectId);

        if (principal.ID == dependent.ID)
        {
            throw new BusinessValidationException("An entity cannot be related to itself.");
        }

        if (await _relationRepository.ExistsAsync(principal.ID, dependent.ID))
        {
            throw new ConflictException($"A relationship from '{principal.NAME}' to '{dependent.NAME}' already exists.");
        }

        await EnsureNoNameClashAsync(principal, dependent);

        var relation = new RELATION_DEFINITION
        {
            PROJECTID = projectId,
            PRINCIPALENTITYID = principal.ID,
            PRINCIPALENTITY = principal,
            DEPENDENTENTITYID = dependent.ID,
            DEPENDENTENTITY = dependent
        };

        await _relationRepository.AddAsync(relation);
        return ToDto(relation);
    }

    public async Task DeleteAsync(int id)
    {
        var relation = await _relationRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Relationship {id} was not found.");

        await _relationRepository.DeleteAsync(relation);
    }

    /// <summary>
    /// "Çok" tarafa eklenecek yabancı anahtar ve navigation, "bir" tarafa eklenecek koleksiyon
    /// mevcut alan adlarıyla çakışmamalı.
    /// </summary>
    private async Task EnsureNoNameClashAsync(ENTITY_DEFINITION principal, ENTITY_DEFINITION dependent)
    {
        var foreignKeyName = _naming.ToForeignKeyName(principal.NAME);

        if (await _propertyRepository.NameExistsAsync(dependent.ID, foreignKeyName) ||
            await _propertyRepository.NameExistsAsync(dependent.ID, principal.NAME))
        {
            throw new BusinessValidationException(
                $"'{dependent.NAME}' already has a field named '{foreignKeyName}' or '{principal.NAME}'. Rename that field first.");
        }

        var collectionName = _naming.Pluralize(dependent.NAME);

        if (await _propertyRepository.NameExistsAsync(principal.ID, collectionName))
        {
            throw new BusinessValidationException(
                $"'{principal.NAME}' already has a field named '{collectionName}'. Rename that field first.");
        }
    }

    private async Task<ENTITY_DEFINITION> GetEntityInProjectAsync(int entityId, int projectId)
    {
        var entity = await _entityRepository.GetByIdAsync(entityId)
            ?? throw new NotFoundException($"Entity {entityId} was not found.");

        if (entity.PROJECTID != projectId)
        {
            throw new BusinessValidationException($"Entity '{entity.NAME}' belongs to another project.");
        }

        return entity;
    }

    private async Task EnsureProjectExistsAsync(int projectId)
    {
        if (await _projectRepository.GetByIdAsync(projectId) is null)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }
    }

    private RelationDefinitionDto ToDto(RELATION_DEFINITION relation) =>
        new(relation.ID,
            relation.PROJECTID,
            relation.PRINCIPALENTITYID,
            relation.PRINCIPALENTITY!.NAME,
            relation.DEPENDENTENTITYID,
            relation.DEPENDENTENTITY!.NAME,
            _naming.ToForeignKeyName(relation.PRINCIPALENTITY.NAME));
}
