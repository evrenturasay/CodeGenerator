using System.Text.RegularExpressions;
using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

public partial class DatabaseIntegrationService : IDatabaseIntegrationService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenerationModelBuilder _modelBuilder;
    private readonly ISqlSchemaGenerator _sqlSchemaGenerator;
    private readonly IDatabaseSchemaApplier _schemaApplier;

    public DatabaseIntegrationService(
        IProjectRepository projectRepository,
        IGenerationModelBuilder modelBuilder,
        ISqlSchemaGenerator sqlSchemaGenerator,
        IDatabaseSchemaApplier schemaApplier)
    {
        _projectRepository = projectRepository;
        _modelBuilder = modelBuilder;
        _sqlSchemaGenerator = sqlSchemaGenerator;
        _schemaApplier = schemaApplier;
    }

    public async Task<DatabaseOperationResult> TestConnectionAsync(DatabaseConnectionRequest request)
    {
        ValidateRequest(request);

        try
        {
            var databaseExists = await _schemaApplier.TestConnectionAsync(request);

            var message = databaseExists
                ? $"Connection successful. Database '{request.Database}' exists."
                : $"Connected to the server. Database '{request.Database}' does not exist yet; it will be created when the schema is applied.";

            return new DatabaseOperationResult(true, message, Array.Empty<string>());
        }
        catch (Exception ex)
        {
            return new DatabaseOperationResult(false, $"Connection failed: {ex.Message}", Array.Empty<string>());
        }
    }

    public async Task<DatabaseOperationResult> ApplySchemaAsync(int projectId, DatabaseConnectionRequest request)
    {
        ValidateRequest(request);

        var project = await _projectRepository.GetWithDetailsAsync(projectId)
            ?? throw new NotFoundException($"Project {projectId} was not found.");

        if (project.ENTITIES.Count == 0)
        {
            throw new BusinessValidationException("Add at least one entity before applying the schema.");
        }

        var model = _modelBuilder.Build(project);
        var script = _sqlSchemaGenerator.GenerateScript(model);
        var tables = model.Entities.Select(e => e.PluralName)
            .Concat(model.JoinTables.Select(j => j.TableName))
            .ToList();

        try
        {
            await _schemaApplier.ApplyScriptAsync(request, script);

            return new DatabaseOperationResult(
                true,
                $"Schema applied to '{request.Database}': {tables.Count} tables ({string.Join(", ", tables)}).",
                tables);
        }
        catch (Exception ex)
        {
            return new DatabaseOperationResult(false, $"Schema could not be applied: {ex.Message}", Array.Empty<string>());
        }
    }

    private static void ValidateRequest(DatabaseConnectionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Host))
        {
            throw new BusinessValidationException("Server is required.");
        }

        if (request.Port is < 1 or > 65535)
        {
            throw new BusinessValidationException("Port must be between 1 and 65535.");
        }

        // Veritabanı adı CREATE DATABASE komutunda kullanıldığı için yalnızca güvenli karakterlere izin verilir.
        if (string.IsNullOrWhiteSpace(request.Database) || !DatabaseNameRegex().IsMatch(request.Database))
        {
            throw new BusinessValidationException(
                "Database name must start with a letter or '_' and contain only English letters, digits or '_' (max 63).");
        }

        if (string.IsNullOrWhiteSpace(request.Username))
        {
            throw new BusinessValidationException("Username is required.");
        }
    }

    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]{0,62}$")]
    private static partial Regex DatabaseNameRegex();
}
