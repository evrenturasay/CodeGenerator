using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Bir varlık için EF Core entity sınıfını üretir (Entities/Product.cs).</summary>
public interface IEntityClassGenerator
{
    GeneratedFile Generate(GenerationModel model, EntityModel entity);
}
