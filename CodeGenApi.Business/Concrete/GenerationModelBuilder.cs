using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.Common.Enum;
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
        var relations = project.RELATIONS.OrderBy(r => r.ID).ToList();

        var entities = project.ENTITIES
            .OrderBy(e => e.ID)
            .Select(e => BuildEntity(e, relations))
            .ToList();

        var joinTables = relations
            .Where(r => r.RELATIONTYPE == RelationType.ManyToMany)
            .Select(BuildJoinTable)
            .ToList();

        EnsureUniqueTableNames(entities, joinTables);

        var rootNamespace = _naming.ToNamespace(project.NAME);

        // Namespace bir varlık adıyla aynıysa (örn. proje "Product", varlık "Product") derleyici ikisini karıştırır.
        if (entities.Any(e => e.Name == rootNamespace))
        {
            rootNamespace += "Api";
        }

        return new GenerationModel(project.NAME, rootNamespace, _naming.ToDatabaseName(project.NAME), entities, joinTables);
    }

    private EntityModel BuildEntity(ENTITY_DEFINITION entity, IReadOnlyList<RELATION_DEFINITION> relations)
    {
        var properties = entity.PROPERTIES
            .OrderBy(p => p.ID)
            .Select(p => new PropertyModel(p.NAME, p.DATATYPE, p.ISREQUIRED, p.MAXLENGTH, p.ISUNIQUE))
            .ToList();

        // Bire-çok ve bire-birde yabancı anahtar Dependent taraftadır.
        var foreignKeys = relations
            .Where(r => r.DEPENDENTENTITYID == entity.ID && r.RELATIONTYPE != RelationType.ManyToMany)
            .Select(r => new ForeignKeyModel(
                _naming.ToForeignKeyName(r.PRINCIPALENTITY!.NAME),
                r.PRINCIPALENTITY.NAME,
                _naming.Pluralize(r.PRINCIPALENTITY.NAME),
                r.RELATIONTYPE == RelationType.OneToOne))
            .ToList();

        var collections = relations
            .Where(r => r.PRINCIPALENTITYID == entity.ID && r.RELATIONTYPE == RelationType.OneToMany)
            .Select(r => new CollectionModel(r.DEPENDENTENTITY!.NAME, _naming.Pluralize(r.DEPENDENTENTITY.NAME)))
            .ToList();

        var references = relations
            .Where(r => r.PRINCIPALENTITYID == entity.ID && r.RELATIONTYPE == RelationType.OneToOne)
            .Select(r => new ReferenceModel(r.DEPENDENTENTITY!.NAME))
            .ToList();

        // Çoka-çokta iki taraf da karşı tarafın koleksiyonunu alır.
        var manyToMany = relations
            .Where(r => r.RELATIONTYPE == RelationType.ManyToMany &&
                        (r.PRINCIPALENTITYID == entity.ID || r.DEPENDENTENTITYID == entity.ID))
            .Select(r => r.PRINCIPALENTITYID == entity.ID
                ? new ManyToManyNavigationModel(r.DEPENDENTENTITY!.NAME, _naming.Pluralize(r.DEPENDENTENTITY.NAME))
                : new ManyToManyNavigationModel(r.PRINCIPALENTITY!.NAME, _naming.Pluralize(r.PRINCIPALENTITY.NAME)))
            .ToList();

        var model = new EntityModel(
            entity.NAME, _naming.Pluralize(entity.NAME), properties, foreignKeys, collections, references, manyToMany);
        EnsureUniqueMemberNames(model);

        return model;
    }

    private JoinTableModel BuildJoinTable(RELATION_DEFINITION relation)
    {
        var principal = relation.PRINCIPALENTITY!.NAME;
        var dependent = relation.DEPENDENTENTITY!.NAME;

        return new JoinTableModel(
            _naming.ToJoinTableName(principal, dependent),
            principal,
            _naming.Pluralize(principal),
            _naming.ToForeignKeyName(principal),
            _naming.Pluralize(dependent),
            dependent,
            _naming.Pluralize(dependent),
            _naming.ToForeignKeyName(dependent),
            _naming.Pluralize(principal));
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
        memberNames.AddRange(entity.References.Select(r => r.DependentEntityName));
        memberNames.AddRange(entity.ManyToManyNavigations.Select(m => m.PropertyName));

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

    /// <summary>Ara tablo adı bir varlığın tablo adıyla (veya başka bir ara tabloyla) aynı olmamalı.</summary>
    private static void EnsureUniqueTableNames(IEnumerable<EntityModel> entities, IEnumerable<JoinTableModel> joinTables)
    {
        var duplicate = entities.Select(e => e.PluralName)
            .Concat(joinTables.Select(j => j.TableName))
            .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicate is not null)
        {
            throw new BusinessValidationException(
                $"More than one table would be named '{duplicate.Key}'. Rename an entity or remove the many-to-many relationship.");
        }
    }
}
