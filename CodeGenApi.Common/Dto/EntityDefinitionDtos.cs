namespace CodeGenApi.Common.Dto;

public record EntityDefinitionDto(int Id, int ProjectId, string Name, int PropertyCount);

public record CreateEntityDefinitionRequest(string Name);

public record UpdateEntityDefinitionRequest(string Name);
