using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.Common.Enum;
using CodeGenApi.Business.Helper;

namespace CodeGenApi.Business.Concrete;

public class EntityClassGenerator : IEntityClassGenerator
{
    private readonly ICSharpTypeMapper _typeMapper;

    public EntityClassGenerator(ICSharpTypeMapper typeMapper)
    {
        _typeMapper = typeMapper;
    }

    public GeneratedFile Generate(GenerationModel model, EntityModel entity)
    {
        var w = new CodeWriter();

        w.Line("using System.ComponentModel.DataAnnotations;")
         .Line()
         .Line($"namespace {model.Namespace}.Entities;")
         .Line()
         .Line($"public class {entity.Name}")
         .OpenBlock()
         .Line("public int Id { get; set; }");

        foreach (var property in entity.Properties)
        {
            w.Line();
            WriteProperty(w, property);
        }

        foreach (var foreignKey in entity.ForeignKeys)
        {
            w.Line()
             .Line($"public int {foreignKey.PropertyName} {{ get; set; }}")
             .Line()
             .Line($"public {foreignKey.PrincipalEntityName}? {foreignKey.PrincipalEntityName} {{ get; set; }}");
        }

        foreach (var collection in entity.Collections)
        {
            w.Line()
             .Line($"public List<{collection.DependentEntityName}> {collection.DependentPluralName} {{ get; set; }} = new();");
        }

        // Bire-bir: yabancı anahtarı olmayan taraftaki tekil navigation (örn. User.Profile).
        foreach (var reference in entity.References)
        {
            w.Line()
             .Line($"public {reference.DependentEntityName}? {reference.DependentEntityName} {{ get; set; }}");
        }

        // Çoka-çok: karşı tarafın koleksiyonu (örn. Student.Courses); bağlantı ara tabloda tutulur.
        foreach (var navigation in entity.ManyToManyNavigations)
        {
            w.Line()
             .Line($"public List<{navigation.TargetEntityName}> {navigation.PropertyName} {{ get; set; }} = new();");
        }

        w.CloseBlock();

        return new GeneratedFile($"Entities/{entity.Name}.cs", w.ToString());
    }

    private void WriteProperty(CodeWriter w, PropertyModel property)
    {
        var isString = property.DataType == PropertyDataType.String;

        if (property.IsRequired && isString)
        {
            w.Line("[Required]");
        }

        if (isString && property.MaxLength is { } maxLength)
        {
            w.Line($"[MaxLength({maxLength})]");
        }

        var initializer = property.IsRequired && isString ? " = string.Empty;" : string.Empty;
        w.Line($"public {_typeMapper.Map(property)} {property.Name} {{ get; set; }}{initializer}");
    }
}
