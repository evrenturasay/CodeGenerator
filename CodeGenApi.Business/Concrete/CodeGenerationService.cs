using CodeGenApi.Common.Dto;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.DataAccess.Interfaces;

namespace CodeGenApi.Business.Concrete;

/// <summary>
/// Üreticileri sırayla çalıştırır. Hangi üreticinin nasıl çalıştığını bilmez; yalnızca arayüzlerini tanır.
/// </summary>
public class CodeGenerationService : ICodeGenerationService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenerationModelBuilder _modelBuilder;
    private readonly IEntityClassGenerator _entityClassGenerator;
    private readonly IDbContextGenerator _dbContextGenerator;
    private readonly IControllerGenerator _controllerGenerator;
    private readonly IProjectFileGenerator _projectFileGenerator;
    private readonly ISqlSchemaGenerator _sqlSchemaGenerator;
    private readonly IZipPackager _zipPackager;

    public CodeGenerationService(
        IProjectRepository projectRepository,
        IGenerationModelBuilder modelBuilder,
        IEntityClassGenerator entityClassGenerator,
        IDbContextGenerator dbContextGenerator,
        IControllerGenerator controllerGenerator,
        IProjectFileGenerator projectFileGenerator,
        ISqlSchemaGenerator sqlSchemaGenerator,
        IZipPackager zipPackager)
    {
        _projectRepository = projectRepository;
        _modelBuilder = modelBuilder;
        _entityClassGenerator = entityClassGenerator;
        _dbContextGenerator = dbContextGenerator;
        _controllerGenerator = controllerGenerator;
        _projectFileGenerator = projectFileGenerator;
        _sqlSchemaGenerator = sqlSchemaGenerator;
        _zipPackager = zipPackager;
    }

    public async Task<IReadOnlyList<GeneratedFile>> GenerateFilesAsync(int projectId)
    {
        var model = await BuildModelAsync(projectId);
        return GenerateFiles(model);
    }

    public async Task<GeneratedPackage> GenerateZipAsync(int projectId)
    {
        var model = await BuildModelAsync(projectId);
        var files = GenerateFiles(model);
        var content = _zipPackager.Pack(model.Namespace, files);

        return new GeneratedPackage($"{model.Namespace}.zip", content);
    }

    private async Task<GenerationModel> BuildModelAsync(int projectId)
    {
        var project = await _projectRepository.GetWithDetailsAsync(projectId)
            ?? throw new NotFoundException($"Project {projectId} was not found.");

        if (project.ENTITIES.Count == 0)
        {
            throw new BusinessValidationException("Add at least one entity before generating code.");
        }

        return _modelBuilder.Build(project);
    }

    private List<GeneratedFile> GenerateFiles(GenerationModel model)
    {
        var files = new List<GeneratedFile>();

        files.AddRange(model.Entities.Select(e => _entityClassGenerator.Generate(model, e)));
        files.Add(_dbContextGenerator.Generate(model));
        files.AddRange(model.Entities.Select(e => _controllerGenerator.Generate(model, e)));
        files.AddRange(_projectFileGenerator.Generate(model));
        files.Add(new GeneratedFile("schema.sql", _sqlSchemaGenerator.GenerateScript(model)));

        return files;
    }
}
