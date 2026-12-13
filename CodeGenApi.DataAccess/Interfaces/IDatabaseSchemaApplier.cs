using CodeGenApi.Common.Dto;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// Hedef PostgreSQL sunucusuyla konuşan parça. Npgsql ayrıntılarını Business katmanından gizler.
/// </summary>
public interface IDatabaseSchemaApplier
{
    /// <summary>Sunucuya bağlanmayı dener. Veritabanı henüz yoksa false döner, sunucuya bağlanılamazsa hata fırlatır.</summary>
    Task<bool> TestConnectionAsync(DatabaseConnectionRequest connection);

    /// <summary>Veritabanı yoksa oluşturur ve betiği tek bir transaction içinde çalıştırır.</summary>
    Task ApplyScriptAsync(DatabaseConnectionRequest connection, string script);
}
