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
             .Indent()
             .Line($".WithMany(p => p.{entity.PluralName})")
             .Line($".HasForeignKey(e => e.{foreignKey.PropertyName})")
             .Line(".OnDelete(DeleteBehavior.Cascade);")
             .Unindent();
        }

        w.CloseBlock("});");
    }
}
