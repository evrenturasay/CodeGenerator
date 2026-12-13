using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeGenApi.Controllers;

[ApiController]
[Route("api")]
public class PropertyDefinitionsController : ControllerBase
{
    private readonly IPropertyDefinitionService _propertyService;

    public PropertyDefinitionsController(IPropertyDefinitionService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpGet("entities/{entityId:int}/properties")]
    public async Task<ActionResult<IReadOnlyList<PropertyDefinitionDto>>> GetByEntity(int entityId) =>
        Ok(await _propertyService.GetByEntityIdAsync(entityId));

    [HttpGet("properties/{id:int}")]
    public async Task<ActionResult<PropertyDefinitionDto>> GetById(int id) =>
        Ok(await _propertyService.GetByIdAsync(id));

    [HttpPost("entities/{entityId:int}/properties")]
    public async Task<ActionResult<PropertyDefinitionDto>> Create(int entityId, CreatePropertyDefinitionRequest request)
    {
        var created = await _propertyService.CreateAsync(entityId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("properties/{id:int}")]
    public async Task<ActionResult<PropertyDefinitionDto>> Update(int id, UpdatePropertyDefinitionRequest request) =>
        Ok(await _propertyService.UpdateAsync(id, request));

    [HttpDelete("properties/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _propertyService.DeleteAsync(id);
        return NoContent();
    }
}
