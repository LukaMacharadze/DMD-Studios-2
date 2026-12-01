using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class InventoryMovementConfiguration
    : IEntityTypeConfiguration<InventoryMovement>
{
    public void Configure(
        EntityTypeBuilder<InventoryMovement> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.InventoryId)
            .IsRequired();

        builder.Property(x => x.MovementType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.PreviousQuantity)
            .IsRequired();

        builder.Property(x => x.NewQuantity)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_InventoryMovement_Quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_InventoryMovement_PreviousQuantity",
                "\"PreviousQuantity\" >= 0");

            table.HasCheckConstraint(
                "CK_InventoryMovement_NewQuantity",
                "\"NewQuantity\" >= 0");

            table.HasCheckConstraint(
                "CK_InventoryMovement_MovementType",
                "\"MovementType\" IN ('StockIn', 'StockOut', 'Adjustment', 'Return')");
        });

        builder.HasOne<Inventory>()
            .WithMany()
            .HasForeignKey(x => x.InventoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.InventoryId,
            x.CreatedAt
        });
    }
}