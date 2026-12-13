using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Bir varlık için CRUD API controller'ını üretir (Controllers/ProductController.cs).</summary>
public interface IControllerGenerator
{
    GeneratedFile Generate(GenerationModel model, EntityModel entity);
}
