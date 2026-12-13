using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Common.Enum;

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

        if (!Enum.IsDefined(request.RelationType))
        {
            throw new BusinessValidationException("Unknown relationship type.");
        }

        var principal = await GetEntityInProjectAsync(request.PrincipalEntityId, projectId);
        var dependent = await GetEntityInProjectAsync(request.DependentEntityId, projectId);

        if (principal.ID == dependent.ID)
        {
            throw new BusinessValidationException("An entity cannot be related to itself.");
        }

        await EnsureNoConflictingRelationAsync(principal, dependent, request.RelationType);
        await EnsureNoNameClashAsync(principal, dependent, request.RelationType);

        var relation = new RELATION_DEFINITION
        {
            PROJECTID = projectId,
            RELATIONTYPE = request.RelationType,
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
    /// Aynı yönde ikinci bir ilişki kurulamaz. Bire-bir veya çoka-çok ilişkisi olan iki varlık arasına
    /// (hangi yönde olursa olsun) başka bir ilişki eklenemez; aksi halde üretilen navigation'lar çakışır.
    /// </summary>
    private async Task EnsureNoConflictingRelationAsync(
        ENTITY_DEFINITION principal, ENTITY_DEFINITION dependent, RelationType relationType)
    {
        var existing = await _relationRepository.GetBetweenAsync(principal.ID, dependent.ID);

        if (existing.Any(r => r.PRINCIPALENTITYID == principal.ID))
        {
            throw new ConflictException($"A relationship from '{principal.NAME}' to '{dependent.NAME}' already exists.");
        }

        if (existing.Count > 0 &&
            (relationType != RelationType.OneToMany || existing.Any(r => r.RELATIONTYPE != RelationType.OneToMany)))
        {
            throw new ConflictException(
                $"'{principal.NAME}' and '{dependent.NAME}' are already related. Delete that relationship first.");
        }
    }

    /// <summary>
    /// İlişkinin iki tarafa ekleyeceği üyeler (yabancı anahtar, navigation, koleksiyon) mevcut alan adlarıyla çakışmamalı.
    /// </summary>
    private async Task EnsureNoNameClashAsync(
        ENTITY_DEFINITION principal, ENTITY_DEFINITION dependent, RelationType relationType)
    {
        foreach (var (entity, principalSide) in new[] { (principal, true), (dependent, false) })
        {
            var memberNames = _naming.GetRelationMemberNames(relationType, principal.NAME, dependent.NAME, principalSide);

            foreach (var memberName in memberNames)
            {
                if (await _propertyRepository.NameExistsAsync(entity.ID, memberName))
                {
                    throw new BusinessValidationException(
                        $"'{entity.NAME}' already has a field named '{memberName}'. Rename that field first.");
                }
            }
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

    private RelationDefinitionDto ToDto(RELATION_DEFINITION relation)
    {
        var principalName = relation.PRINCIPALENTITY!.NAME;
        var dependentName = relation.DEPENDENTENTITY!.NAME;
        var isManyToMany = relation.RELATIONTYPE == RelationType.ManyToMany;

        return new RelationDefinitionDto(
            relation.ID,
            relation.PROJECTID,
            relation.RELATIONTYPE,
            relation.PRINCIPALENTITYID,
            principalName,
            relation.DEPENDENTENTITYID,
            dependentName,
            isManyToMany ? null : _naming.ToForeignKeyName(principalName),
            isManyToMany ? _naming.ToJoinTableName(principalName, dependentName) : null);
    }
}
