using CodeGenApi.Common.Dto;
using CodeGenApi.DataAccess.Interfaces;
using Npgsql;

namespace CodeGenApi.DataAccess.Concrete;

/// <summary>
/// Kullanıcının girdiği PostgreSQL sunucusuna bağlanır ve üretilen şemayı uygular.
/// </summary>
public class NpgsqlSchemaApplier : IDatabaseSchemaApplier
{
    private const string MaintenanceDatabase = "postgres";
    private const string InvalidCatalogName = "3D000";

    public async Task<bool> TestConnectionAsync(DatabaseConnectionRequest connection)
    {
        try
        {
            await using var target = new NpgsqlConnection(BuildConnectionString(connection, connection.Database));
            await target.OpenAsync();
            return true;
        }
        catch (PostgresException ex) when (ex.SqlState == InvalidCatalogName)
        {
            // Veritabanı yok: en azından sunucuya bağlanılabildiğini doğrula.
            await using var server = new NpgsqlConnection(BuildConnectionString(connection, MaintenanceDatabase));
            await server.OpenAsync();
            return false;
        }
    }

    public async Task ApplyScriptAsync(DatabaseConnectionRequest connection, string script)
    {
        await EnsureDatabaseExistsAsync(connection);

        await using var target = new NpgsqlConnection(BuildConnectionString(connection, connection.Database));
        await target.OpenAsync();
        await using var transaction = await target.BeginTransactionAsync();

        await using (var command = new NpgsqlCommand(script, target, transaction))
        {
            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    private static async Task EnsureDatabaseExistsAsync(DatabaseConnectionRequest connection)
    {
        await using var server = new NpgsqlConnection(BuildConnectionString(connection, MaintenanceDatabase));
        await server.OpenAsync();

        await using var exists = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name", server);
        exists.Parameters.AddWithValue("name", connection.Database);

        if (await exists.ExecuteScalarAsync() is null)
        {
            // Veritabanı adı servis katmanında yalnızca harf, rakam ve '_' içerecek şekilde doğrulanır.
            await using var create = new NpgsqlCommand($"CREATE DATABASE \"{connection.Database}\"", server);
            await create.ExecuteNonQueryAsync();
        }
    }

    private static string BuildConnectionString(DatabaseConnectionRequest connection, string database)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = connection.Host,
            Port = connection.Port,
            Database = database,
            Username = connection.Username,
            Password = connection.Password,
            Timeout = 5
        };

        return builder.ConnectionString;
    }
}
