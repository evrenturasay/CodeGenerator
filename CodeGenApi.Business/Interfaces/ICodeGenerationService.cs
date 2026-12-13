using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

public interface ICodeGenerationService
{
    /// <summary>Projenin tüm dosyalarını üretir (önizleme için).</summary>
    Task<IReadOnlyList<GeneratedFile>> GenerateFilesAsync(int projectId);

    /// <summary>Projenin tüm dosyalarını üretip tek bir zip olarak döner.</summary>
    Task<GeneratedPackage> GenerateZipAsync(int projectId);
}
