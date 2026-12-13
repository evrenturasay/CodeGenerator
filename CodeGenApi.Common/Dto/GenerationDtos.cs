namespace CodeGenApi.Common.Dto;

/// <summary>Üretilen tek bir dosya: proje içindeki yolu ve içeriği.</summary>
public record GeneratedFile(string Path, string Content);

/// <summary>Zip olarak indirilecek üretilmiş proje.</summary>
public record GeneratedPackage(string FileName, byte[] Content);
