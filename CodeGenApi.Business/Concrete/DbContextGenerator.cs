using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.Common.Enum;
using CodeGenApi.Business.Helper;

namespace CodeGenApi.Business.Concrete;

public class DbContextGenerator : IDbContextGenerator
{
    public GeneratedFile Generate(GenerationModel model)
    {
        var w = new CodeWriter();

        w.Line("using Microsoft.EntityFrameworkCore;")
         .Line($"using {model.Namespace}.Entities;")
         .Line()
         .Line($"namespace {model.Namespace}.Data;")
         .Line()
         .Line("public class AppDbContext : DbContext")
         .OpenBlock()
         .Line("public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)")
         .OpenBlock()
         .CloseBlock();

        foreach (var entity in model.Entities)
        {
            w.Line()
             .Line($"public DbSet<{entity.Name}> {entity.PluralName} => Set<{entity.Name}>();");
        }

        w.Line()
         .Line("protected override void OnModelCreating(ModelBuilder modelBuilder)")
         .OpenBlock();

        for (var i = 0; i < model.Entities.Count; i++)
        {
            if (i > 0)
            {
                w.Line();
            }

            WriteEntityConfiguration(w, model.Entities[i]);
        }

        foreach (var joinTable in model.JoinTables)
        {
            w.Line();
            WriteManyToManyConfiguration(w, joinTable);
        }

        w.CloseBlock()
         .CloseBlock();

        return new GeneratedFile("Data/AppDbContext.cs", w.ToString());
    }

    private static void WriteEntityConfiguration(CodeWriter w, EntityModel entity)
    {
        w.Line($"modelBuilder.Entity<{entity.Name}>(entity =>")
         .OpenBlock()
         .Line($"entity.ToTable(\"{entity.PluralName}\");");

        foreach (var property in entity.Properties.Where(p => p.DataType == PropertyDataType.DateTime))
        {
            w.Line($"entity.Property(e => e.{property.Name}).HasColumnType(\"timestamp without time zone\");");
        }

        foreach (var property in entity.Properties.Where(p => p.IsUnique))
        {
            w.Line($"entity.HasIndex(e => e.{property.Name}).IsUnique();");
        }

        foreach (var foreignKey in entity.ForeignKeys)
        {
            w.Line($"entity.HasOne(e => e.{foreignKey.PrincipalEntityName})")
             .Indent();

            if (foreignKey.IsOneToOne)
            {
                // Bire-bir: karşı tarafta tekil navigation; EF Core yabancı anahtara benzersiz indeks koyar.
                w.Line($".WithOne(p => p.{entity.Name})")
                 .Line($".HasForeignKey<{entity.Name}>(e => e.{foreignKey.PropertyName})");
            }
            else
            {
                w.Line($".WithMany(p => p.{entity.PluralName})")
                 .Line($".HasForeignKey(e => e.{foreignKey.PropertyName})");
            }

            w.Line(".OnDelete(DeleteBehavior.Cascade);")
             .Unindent();
        }

        w.CloseBlock("});");
    }

    /// <summary>
    /// Çoka-çok ilişki: ara tablonun adı ve kolonları açıkça verilir; böylece schema.sql ile birebir aynı olur.
    /// </summary>
    private static void WriteManyToManyConfiguration(CodeWriter w, JoinTableModel join)
    {
        w.Line($"modelBuilder.Entity<{join.LeftEntityName}>()")
         .Indent()
         .Line($".HasMany(e => e.{join.LeftNavigationName})")
         .Line($".WithMany(e => e.{join.RightNavigationName})")
         .Line(".UsingEntity(")
         .Indent()
         .Line($"\"{join.TableName}\",")
         .Line($"r => r.HasOne(typeof({join.RightEntityName})).WithMany().HasForeignKey(\"{join.RightKeyName}\").OnDelete(DeleteBehavior.Cascade),")
         .Line($"l => l.HasOne(typeof({join.LeftEntityName})).WithMany().HasForeignKey(\"{join.LeftKeyName}\").OnDelete(DeleteBehavior.Cascade),")
         .Line("j =>")
         .OpenBlock()
         .Line($"j.ToTable(\"{join.TableName}\");")
         .Line($"j.HasKey(\"{join.LeftKeyName}\", \"{join.RightKeyName}\");")
         .CloseBlock("});")
         .Unindent()
         .Unindent();
    }
}
