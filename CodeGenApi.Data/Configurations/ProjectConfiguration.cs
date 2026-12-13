using CodeGenApi.Common.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeGenApi.Data.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<PROJECT>
{
    public void Configure(EntityTypeBuilder<PROJECT> builder)
    {
        builder.ToTable("project");

        builder.Property(p => p.NAME).HasMaxLength(100).IsRequired();
        builder.Property(p => p.DESCRIPTION).HasColumnType("text");
        builder.Property(p => p.CREATEDAT).IsRequired();

        builder.HasIndex(p => p.NAME).IsUnique();

        builder.HasMany(p => p.ENTITIES)
            .WithOne(e => e.PROJECT)
            .HasForeignKey(e => e.PROJECTID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.RELATIONS)
            .WithOne(r => r.PROJECT)
            .HasForeignKey(r => r.PROJECTID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
