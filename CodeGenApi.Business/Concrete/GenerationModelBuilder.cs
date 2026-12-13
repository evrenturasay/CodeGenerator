using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.Common.Model;

namespace CodeGenApi.Business.Concrete;

public class GenerationModelBuilder : IGenerationModelBuilder
{
    private readonly INamingConventionService _naming;

    public GenerationModelBuilder(INamingConventionService naming)
    {
        _naming = naming;
    }

    public GenerationModel Build(PROJECT project)
    {
        var entities = project.ENTITIES
            .OrderBy(e => e.ID)
            .Select(e => BuildEntity(e, project.RELATIONS))
            .ToList();

        var rootNamespace = _naming.ToNamespace(project.NAME);

        // Namespace bir varlık adıyla aynıysa (örn. proje "Product", varlık "Product") derleyici ikisini karıştırır.
        if (entities.Any(e => e.Name == rootNamespace))
        {
            rootNamespace += "Api";
        }

        return new GenerationModel(project.NAME, rootNamespace, _naming.ToDatabaseName(project.NAME), entities);
    }

    private EntityModel BuildEntity(ENTITY_DEFINITION entity, IEnumerable<RELATION_DEFINITION> relations)
    {
        var properties = entity.PROPERTIES
            .OrderBy(p => p.ID)
            .Select(p => new PropertyModel(p.NAME, p.DATATYPE, p.ISREQUIRED, p.MAXLENGTH, p.ISUNIQUE))
            .ToList();

        var foreignKeys = relations
            .Where(r => r.DEPENDENTENTITYID == entity.ID)
            .OrderBy(r => r.ID)
            .Select(r => new ForeignKeyModel(
                _naming.ToForeignKeyName(r.PRINCIPALENTITY!.NAME),
                r.PRINCIPALENTITY.NAME,
                _naming.Pluralize(r.PRINCIPALENTITY.NAME)))
            .ToList();

        var collections = relations
            .Where(r => r.PRINCIPALENTITYID == entity.ID)
            .OrderBy(r => r.ID)
            .Select(r => new CollectionModel(r.DEPENDENTENTITY!.NAME, _naming.Pluralize(r.DEPENDENTENTITY.NAME)))
            .ToList();

        var model = new EntityModel(entity.NAME, _naming.Pluralize(entity.NAME), properties, foreignKeys, collections);
        EnsureUniqueMemberNames(model);

        return model;
    }

    /// <summary>
    /// Sınıftaki tüm üye adları (Id, alanlar, yabancı anahtarlar, navigation'lar) birbirinden ve sınıf adından farklı olmalı;
    /// aksi halde üretilen kod derlenmez.
    /// </summary>
    private static void EnsureUniqueMemberNames(EntityModel entity)
    {
        var memberNames = new List<string> { "Id" };
        memberNames.AddRange(entity.Properties.Select(p => p.Name));
        memberNames.AddRange(entity.ForeignKeys.Select(f => f.PropertyName));
        memberNames.AddRange(entity.ForeignKeys.Select(f => f.PrincipalEntityName));
        memberNames.AddRange(entity.Collections.Select(c => c.DependentPluralName));

        var duplicate = memberNames
            .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicate is not null)
        {
            throw new BusinessValidationException(
                $"Entity '{entity.Name}' has more than one member named '{duplicate.Key}'. Rename the field or remove the relationship.");
        }

        if (memberNames.Contains(entity.Name, StringComparer.OrdinalIgnoreCase))
        {
            throw new BusinessValidationException(
                $"Entity '{entity.Name}' has a member with the same name as the entity. Rename the field or remove the relationship.");
        }
    }
}
