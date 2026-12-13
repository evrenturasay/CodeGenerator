using CodeGenApi.Business.Concrete;
using CodeGenApi.Business.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CodeGenApi.Business;

public static class DependencyInjection
{
    /// <summary>
    /// Business katmanının servislerini ve kod üreticilerini kaydeder. Her interface kendi sınıfına ayrı ayrı bağlanır.
    /// </summary>
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IEntityDefinitionService, EntityDefinitionService>();
        services.AddScoped<IPropertyDefinitionService, PropertyDefinitionService>();
        services.AddScoped<IRelationDefinitionService, RelationDefinitionService>();
        services.AddScoped<ICodeGenerationService, CodeGenerationService>();
        services.AddScoped<IDatabaseIntegrationService, DatabaseIntegrationService>();

        services.AddSingleton<INamingConventionService, NamingConventionService>();
        services.AddSingleton<IIdentifierValidator, IdentifierValidator>();
        services.AddSingleton<IGenerationModelBuilder, GenerationModelBuilder>();

        // Kod üreticiler
        services.AddSingleton<ICSharpTypeMapper, CSharpTypeMapper>();
        services.AddSingleton<ISqlTypeMapper, PostgresTypeMapper>();
        services.AddSingleton<IEntityClassGenerator, EntityClassGenerator>();
        services.AddSingleton<IDbContextGenerator, DbContextGenerator>();
        services.AddSingleton<IControllerGenerator, ControllerGenerator>();
        services.AddSingleton<IProjectFileGenerator, ProjectFileGenerator>();
        services.AddSingleton<ISqlSchemaGenerator, PostgresSchemaGenerator>();
        services.AddSingleton<IZipPackager, ZipPackager>();

        return services;
    }
}
