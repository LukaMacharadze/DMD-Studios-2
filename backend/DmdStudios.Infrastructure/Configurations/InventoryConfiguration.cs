using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class InventoryConfiguration
    : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.HasIndex(x => x.ProductId)
            .IsUnique();

        builder.Property(x => x.Quantity)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.MinimumStock)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Inventory_Quantity",
                "\"Quantity\" >= 0");

            table.HasCheckConstraint(
                "CK_Inventory_MinimumStock",
                "\"MinimumStock\" >= 0");
        });

        builder.HasOne<Product>()
            .WithOne()
            .HasForeignKey<Inventory>(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}