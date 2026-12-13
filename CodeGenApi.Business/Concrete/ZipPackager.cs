using System.IO.Compression;
using System.Text;
using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

public class ZipPackager : IZipPackager
{
    public byte[] Pack(string rootFolder, IReadOnlyList<GeneratedFile> files)
    {
        using var stream = new MemoryStream();

        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var file in files)
            {
                var entry = archive.CreateEntry($"{rootFolder}/{file.Path}", CompressionLevel.Optimal);

                using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                writer.Write(file.Content);
            }
        }

        return stream.ToArray();
    }
}
