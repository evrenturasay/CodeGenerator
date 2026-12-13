using CodeGenApi.Common.Enum;

namespace CodeGenApi.Common.Dto;

public record PropertyDefinitionDto(
    int Id,
    int EntityDefinitionId,
    string Name,
    PropertyDataType DataType,
    bool IsRequired,
    int? MaxLength,
    bool IsUnique);

public record CreatePropertyDefinitionRequest(
    string Name,
    PropertyDataType DataType,
    bool IsRequired,
    int? MaxLength,
    bool IsUnique);

public record UpdatePropertyDefinitionRequest(
    string Name,
    PropertyDataType DataType,
    bool IsRequired,
    int? MaxLength,
    bool IsUnique);
