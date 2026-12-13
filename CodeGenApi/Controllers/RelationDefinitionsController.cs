using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeGenApi.Controllers;

[ApiController]
[Route("api")]
public class RelationDefinitionsController : ControllerBase
{
    private readonly IRelationDefinitionService _relationService;

    public RelationDefinitionsController(IRelationDefinitionService relationService)
    {
        _relationService = relationService;
    }

    [HttpGet("projects/{projectId:int}/relations")]
    public async Task<ActionResult<IReadOnlyList<RelationDefinitionDto>>> GetByProject(int projectId) =>
        Ok(await _relationService.GetByProjectIdAsync(projectId));

    [HttpPost("projects/{projectId:int}/relations")]
    public async Task<ActionResult<RelationDefinitionDto>> Create(int projectId, CreateRelationDefinitionRequest request)
    {
        var created = await _relationService.CreateAsync(projectId, request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpDelete("relations/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _relationService.DeleteAsync(id);
        return NoContent();
    }
}
