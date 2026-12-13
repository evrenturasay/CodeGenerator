using CodeGenApi.Common.Model;
using Microsoft.EntityFrameworkCore;

namespace CodeGenApi.Data;

/// <summary>
/// Aracın kendi veritabanı (codegen_db). Tablo ve kolon adları küçük harfle oluşturulur.
/// </summary>
public class CodeGenContext : DbContext
{
    public CodeGenContext(DbContextOptions<CodeGenContext> options) : base(options)
    {
    }

    public DbSet<PROJECT> PROJECT => Set<PROJECT>();

    public DbSet<ENTITY_DEFINITION> ENTITY_DEFINITION => Set<ENTITY_DEFINITION>();

    public DbSet<PROPERTY_DEFINITION> PROPERTY_DEFINITION => Set<PROPERTY_DEFINITION>();

    public DbSet<RELATION_DEFINITION> RELATION_DEFINITION => Set<RELATION_DEFINITION>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CodeGenContext).Assembly);
    }
}
