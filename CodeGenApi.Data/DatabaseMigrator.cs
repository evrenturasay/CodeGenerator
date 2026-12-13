using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeGenApi.Data;

public static class DatabaseMigrator
{
    /// <summary>
    /// Uygulama açılırken bekleyen migration'ları uygular; codegen_db yoksa oluşturur.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CodeGenContext>();
        await context.Database.MigrateAsync();
    }
}
