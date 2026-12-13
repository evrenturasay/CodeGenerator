using CodeGenApi.Common.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeGenApi.Data.Configurations;

public class RelationDefinitionConfiguration : IEntityTypeConfiguration<RELATION_DEFINITION>
{
    public void Configure(EntityTypeBuilder<RELATION_DEFINITION> builder)
    {
        builder.ToTable("relation_definition");

        // Enum okunabilir olsun diye metin olarak saklanır ("OneToMany", "OneToOne", "ManyToMany").
        builder.Property(r => r.RELATIONTYPE).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Bir varlık silinince ona bağlı ilişkiler de silinir.
        builder.HasOne(r => r.PRINCIPALENTITY)
            .WithMany()
            .HasForeignKey(r => r.PRINCIPALENTITYID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.DEPENDENTENTITY)
            .WithMany()
            .HasForeignKey(r => r.DEPENDENTENTITYID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.PRINCIPALENTITYID, r.DEPENDENTENTITYID }).IsUnique();
    }
}
