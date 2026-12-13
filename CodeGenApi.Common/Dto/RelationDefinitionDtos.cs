namespace CodeGenApi.Common.Dto;

public record RelationDefinitionDto(
    int Id,
    int ProjectId,
    int PrincipalEntityId,
    string PrincipalEntityName,
    int DependentEntityId,
    string DependentEntityName,
    string ForeignKeyName);

public record CreateRelationDefinitionRequest(int PrincipalEntityId, int DependentEntityId);
