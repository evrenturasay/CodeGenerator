using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Tüm varlıklar için AppDbContext sınıfını üretir (Data/AppDbContext.cs).</summary>
public interface IDbContextGenerator
{
    GeneratedFile Generate(GenerationModel model);
}
