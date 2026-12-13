using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Tabloları oluşturan PostgreSQL betiğini üretir (schema.sql).</summary>
public interface ISqlSchemaGenerator
{
    string GenerateScript(GenerationModel model);
}
