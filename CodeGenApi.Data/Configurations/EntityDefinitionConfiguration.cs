using CodeGenApi.Common.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeGenApi.Data.Configurations;

public class EntityDefinitionConfiguration : IEntityTypeConfiguration<ENTITY_DEFINITION>
{
    public void Configure(EntityTypeBuilder<ENTITY_DEFINITION> builder)
    {
        builder.ToTable("entity_definition");

        builder.Property(e => e.NAME).HasMaxLength(100).IsRequired();

        builder.HasIndex(e => new { e.PROJECTID, e.NAME }).IsUnique();

        builder.HasMany(e => e.PROPERTIES)
            .WithOne(p => p.ENTITYDEFINITION)
            .HasForeignKey(p => p.ENTITYDEFINITIONID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
