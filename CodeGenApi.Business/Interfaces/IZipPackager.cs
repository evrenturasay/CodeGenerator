using CodeGenApi.Common.Dto;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Üretilen dosyaları tek bir zip dosyasında toplar.</summary>
public interface IZipPackager
{
    /// <param name="rootFolder">Zip içindeki kök klasör adı.</param>
    /// <param name="files">Paketlenecek dosyalar.</param>
    byte[] Pack(string rootFolder, IReadOnlyList<GeneratedFile> files);
}
