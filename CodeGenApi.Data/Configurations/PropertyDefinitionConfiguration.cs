using CodeGenApi.Common.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeGenApi.Data.Configurations;

public class PropertyDefinitionConfiguration : IEntityTypeConfiguration<PROPERTY_DEFINITION>
{
    public void Configure(EntityTypeBuilder<PROPERTY_DEFINITION> builder)
    {
        builder.ToTable("property_definition");

        builder.Property(p => p.NAME).HasMaxLength(100).IsRequired();

        // Enum veritabanında okunabilir olması için metin olarak saklanır ("String", "Decimal"...).
        builder.Property(p => p.DATATYPE).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(p => new { p.ENTITYDEFINITIONID, p.NAME }).IsUnique();
    }
}
