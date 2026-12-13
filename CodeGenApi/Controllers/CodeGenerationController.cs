using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeGenApi.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/code")]
public class CodeGenerationController : ControllerBase
{
    private readonly ICodeGenerationService _codeGenerationService;

    public CodeGenerationController(ICodeGenerationService codeGenerationService)
    {
        _codeGenerationService = codeGenerationService;
    }

    /// <summary>Üretilen dosyaları önizleme için döner.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GeneratedFile>>> Preview(int projectId) =>
        Ok(await _codeGenerationService.GenerateFilesAsync(projectId));

    /// <summary>Üretilen projeyi zip olarak indirir.</summary>
    [HttpGet("zip")]
    public async Task<IActionResult> DownloadZip(int projectId)
    {
        var package = await _codeGenerationService.GenerateZipAsync(projectId);
        return File(package.Content, "application/zip", package.FileName);
    }
}
