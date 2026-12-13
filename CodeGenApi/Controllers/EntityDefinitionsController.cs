using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeGenApi.Controllers;

[ApiController]
[Route("api")]
public class EntityDefinitionsController : ControllerBase
{
    private readonly IEntityDefinitionService _entityService;

    public EntityDefinitionsController(IEntityDefinitionService entityService)
    {
        _entityService = entityService;
    }

    [HttpGet("projects/{projectId:int}/entities")]
    public async Task<ActionResult<IReadOnlyList<EntityDefinitionDto>>> GetByProject(int projectId) =>
        Ok(await _entityService.GetByProjectIdAsync(projectId));

    [HttpGet("entities/{id:int}")]
    public async Task<ActionResult<EntityDefinitionDto>> GetById(int id) =>
        Ok(await _entityService.GetByIdAsync(id));

    [HttpPost("projects/{projectId:int}/entities")]
    public async Task<ActionResult<EntityDefinitionDto>> Create(int projectId, CreateEntityDefinitionRequest request)
    {
        var created = await _entityService.CreateAsync(projectId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("entities/{id:int}")]
    public async Task<ActionResult<EntityDefinitionDto>> Update(int id, UpdateEntityDefinitionRequest request) =>
        Ok(await _entityService.UpdateAsync(id, request));

    [HttpDelete("entities/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _entityService.DeleteAsync(id);
        return NoContent();
    }
}
