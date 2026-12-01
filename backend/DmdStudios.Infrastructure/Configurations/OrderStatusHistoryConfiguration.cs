using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class OrderStatusHistoryConfiguration
    : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(
        EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderId)
            .IsRequired();

        builder.Property(x => x.ChangedByUserId)
            .IsRequired(false);

        builder.Property(x => x.PreviousStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired(false);

        builder.Property(x => x.NewStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Comment)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_OrderStatusHistory_PreviousStatus",
                "\"PreviousStatus\" IS NULL OR " +
                "\"PreviousStatus\" IN ('Pending', 'Paid', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");

            table.HasCheckConstraint(
                "CK_OrderStatusHistory_NewStatus",
                "\"NewStatus\" IN ('Pending', 'Paid', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");
        });

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.OrderId,
            x.CreatedAt
        });
    }
}