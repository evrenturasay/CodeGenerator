using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Projeyi çalıştırmak için gereken dosyaları üretir (Program.cs, appsettings.json, .csproj).</summary>
public interface IProjectFileGenerator
{
    IReadOnlyList<GeneratedFile> Generate(GenerationModel model);
}
