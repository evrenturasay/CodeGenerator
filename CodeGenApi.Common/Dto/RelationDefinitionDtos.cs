using CodeGenApi.Common.Enum;

namespace CodeGenApi.Common.Dto;

/// <summary>
/// ForeignKeyName yalnızca bire-çok ve bire-bir ilişkilerde doludur; çoka-çokta JoinTableName doludur.
/// </summary>
public record RelationDefinitionDto(
    int Id,
    int ProjectId,
    RelationType RelationType,
    int PrincipalEntityId,
    string PrincipalEntityName,
    int DependentEntityId,
    string DependentEntityName,
    string? ForeignKeyName,
    string? JoinTableName);

public record CreateRelationDefinitionRequest(
    int PrincipalEntityId,
    int DependentEntityId,
    RelationType RelationType = RelationType.OneToMany);
