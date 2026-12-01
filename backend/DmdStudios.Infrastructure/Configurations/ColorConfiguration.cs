using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class ColorConfiguration : IEntityTypeConfiguration<Color>
{
    public void Configure(EntityTypeBuilder<Color> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.HexCode)
            .IsRequired()
            .HasMaxLength(7);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Color_HexCode",
                "\"HexCode\" ~ '^#[0-9A-Fa-f]{6}$'");
        });

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);
    }
}