using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeGenApi.Controllers;

[ApiController]
[Route("api")]
public class DatabaseIntegrationController : ControllerBase
{
    private readonly IDatabaseIntegrationService _databaseService;

    public DatabaseIntegrationController(IDatabaseIntegrationService databaseService)
    {
        _databaseService = databaseService;
    }

    [HttpPost("database/test")]
    public async Task<ActionResult<DatabaseOperationResult>> TestConnection(DatabaseConnectionRequest request) =>
        Ok(await _databaseService.TestConnectionAsync(request));

    [HttpPost("projects/{projectId:int}/database/apply")]
    public async Task<ActionResult<DatabaseOperationResult>> ApplySchema(int projectId, DatabaseConnectionRequest request) =>
        Ok(await _databaseService.ApplySchemaAsync(projectId, request));
}
