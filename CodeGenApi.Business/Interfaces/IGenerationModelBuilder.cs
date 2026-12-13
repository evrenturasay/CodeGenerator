using CodeGenApi.Business.Model;
using CodeGenApi.Common.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>
/// Veritabanındaki proje tanımını kod üreticilerin kullanacağı modele çevirir.
/// </summary>
public interface IGenerationModelBuilder
{
    /// <param name="project">Varlıkları, alanları ve ilişkileri yüklenmiş proje.</param>
    GenerationModel Build(PROJECT project);
}
