using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Common.Enum;

namespace CodeGenApi.Business.Concrete;

public class PropertyDefinitionService : IPropertyDefinitionService
{
    private const int MaxStringLength = 10000;

    private readonly IPropertyDefinitionRepository _propertyRepository;
    private readonly IEntityDefinitionRepository _entityRepository;
    private readonly IRelationDefinitionRepository _relationRepository;
    private readonly IIdentifierValidator _identifierValidator;
    private readonly INamingConventionService _naming;

    public PropertyDefinitionService(
        IPropertyDefinitionRepository propertyRepository,
        IEntityDefinitionRepository entityRepository,
        IRelationDefinitionRepository relationRepository,
        IIdentifierValidator identifierValidator,
        INamingConventionService naming)
    {
        _propertyRepository = propertyRepository;
        _entityRepository = entityRepository;
        _relationRepository = relationRepository;
        _identifierValidator = identifierValidator;
        _naming = naming;
    }

    public async Task<IReadOnlyList<PropertyDefinitionDto>> GetByEntityIdAsync(int entityDefinitionId)
    {
        await GetExistingEntityAsync(entityDefinitionId);
        var properties = await _propertyRepository.GetByEntityIdAsync(entityDefinitionId);
        return properties.Select(ToDto).ToList();
    }

    public async Task<PropertyDefinitionDto> GetByIdAsync(int id)
    {
        var property = await GetExistingAsync(id);
        return ToDto(property);
    }

    public async Task<PropertyDefinitionDto> CreateAsync(int entityDefinitionId, CreatePropertyDefinitionRequest request)
    {
        var entity = await GetExistingEntityAsync(entityDefinitionId);
        var name = await ValidateNameAsync(entity, request.Name, excludeId: null);

        var property = new PROPERTY_DEFINITION
        {
            ENTITYDEFINITIONID = entity.ID,
            NAME = name,
            DATATYPE = request.DataType,
            ISREQUIRED = request.IsRequired,
            MAXLENGTH = ValidateMaxLength(request.DataType, request.MaxLength),
            ISUNIQUE = request.IsUnique
        };
        EnsureDataTypeIsValid(property.DATATYPE);

        await _propertyRepository.AddAsync(property);
        return ToDto(property);
    }

    public async Task<PropertyDefinitionDto> UpdateAsync(int id, UpdatePropertyDefinitionRequest request)
    {
        var property = await GetExistingAsync(id);
        var entity = await GetExistingEntityAsync(property.ENTITYDEFINITIONID);
        EnsureDataTypeIsValid(request.DataType);

        property.NAME = await ValidateNameAsync(entity, request.Name, excludeId: id);
        property.DATATYPE = request.DataType;
        property.ISREQUIRED = request.IsRequired;
        property.MAXLENGTH = ValidateMaxLength(request.DataType, request.MaxLength);
        property.ISUNIQUE = request.IsUnique;

        await _propertyRepository.UpdateAsync(property);
        return ToDto(property);
    }

    public async Task DeleteAsync(int id)
    {
        var property = await GetExistingAsync(id);
        await _propertyRepository.DeleteAsync(property);
    }

    private async Task<string> ValidateNameAsync(ENTITY_DEFINITION entity, string? rawName, int? excludeId)
    {
        var name = rawName?.Trim() ?? string.Empty;
        _identifierValidator.EnsureValid(name, "Field name");
        name = _naming.ToPascalCase(name);

        if (string.Equals(name, "Id", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessValidationException("The 'Id' field is added to every entity automatically.");
        }

        if (string.Equals(name, entity.NAME, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessValidationException("A field cannot have the same name as its entity.");
        }

        // İlişkilerden gelen yabancı anahtar ve navigation adlarıyla çakışmamalı.
        var asDependent = await _relationRepository.GetByDependentEntityIdAsync(entity.ID);
        var asPrincipal = await _relationRepository.GetByPrincipalEntityIdAsync(entity.ID);

        var relationMemberNames = asDependent
            .SelectMany(r => _naming.GetRelationMemberNames(
                r.RELATIONTYPE, r.PRINCIPALENTITY!.NAME, r.DEPENDENTENTITY!.NAME, principalSide: false))
            .Concat(asPrincipal.SelectMany(r => _naming.GetRelationMemberNames(
                r.RELATIONTYPE, r.PRINCIPALENTITY!.NAME, r.DEPENDENTENTITY!.NAME, principalSide: true)));

        if (relationMemberNames.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            throw new BusinessValidationException($"'{name}' is already used by a relationship of this entity.");
        }

        if (await _propertyRepository.NameExistsAsync(entity.ID, name, excludeId))
        {
            throw new ConflictException($"Entity '{entity.NAME}' already has a field named '{name}'.");
        }

        return name;
    }

    private static int? ValidateMaxLength(PropertyDataType dataType, int? maxLength)
    {
        // Maksimum uzunluk yalnızca metin alanları için anlamlıdır.
        if (dataType != PropertyDataType.String || maxLength is null)
        {
            return null;
        }

        if (maxLength < 1 || maxLength > MaxStringLength)
        {
            throw new BusinessValidationException($"Max length must be between 1 and {MaxStringLength}.");
        }

        return maxLength;
    }

    private static void EnsureDataTypeIsValid(PropertyDataType dataType)
    {
        if (!Enum.IsDefined(dataType))
        {
            throw new BusinessValidationException("Unknown data type.");
        }
    }

    private async Task<ENTITY_DEFINITION> GetExistingEntityAsync(int entityDefinitionId)
    {
        return await _entityRepository.GetByIdAsync(entityDefinitionId)
            ?? throw new NotFoundException($"Entity {entityDefinitionId} was not found.");
    }

    private async Task<PROPERTY_DEFINITION> GetExistingAsync(int id)
    {
        return await _propertyRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Field {id} was not found.");
    }

    private static PropertyDefinitionDto ToDto(PROPERTY_DEFINITION property) =>
        new(property.ID, property.ENTITYDEFINITIONID, property.NAME, property.DATATYPE,
            property.ISREQUIRED, property.MAXLENGTH, property.ISUNIQUE);
}
