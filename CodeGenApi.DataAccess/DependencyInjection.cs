using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.DataAccess.Concrete;
using CodeGenApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeGenApi.DataAccess;

public static class DependencyInjection
{
    /// <summary>
    /// VeritabanÄ± eriÅŸimiyle ilgili somut sÄ±nÄ±flarÄ± kaydeder. Her repository kendi interface'ine ayrÄ± ayrÄ± baÄŸlanÄ±r.
    /// </summary>
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CodeGenContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IEntityDefinitionRepository, EntityDefinitionRepository>();
        services.AddScoped<IPropertyDefinitionRepository, PropertyDefinitionRepository>();
        services.AddScoped<IRelationDefinitionRepository, RelationDefinitionRepository>();

        services.AddScoped<IDatabaseSchemaApplier, NpgsqlSchemaApplier>();

        return services;
    }
}
