using DmdStudios.Core.Entities;
using DmdStudios.Core.Enums;
using DmdStudios.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.OrderNumber)
            .IsUnique();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.DeliveryMethodId)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(OrderStatus.Pending)
            .HasSentinel(OrderStatus.Pending);

        builder.Property(x => x.RecipientName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.RecipientPhone)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.ShippingCity)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ShippingAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Subtotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.DiscountAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.DeliveryFee)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TaxAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.CustomerNote)
            .HasMaxLength(2000)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.CreatedAt
        });

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DeliveryMethod>()
            .WithMany()
            .HasForeignKey(x => x.DeliveryMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Order_Subtotal",
                "\"Subtotal\" >= 0");

            table.HasCheckConstraint(
                "CK_Order_DiscountAmount",
                "\"DiscountAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_Order_DeliveryFee",
                "\"DeliveryFee\" >= 0");

            table.HasCheckConstraint(
                "CK_Order_TaxAmount",
                "\"TaxAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_Order_TotalAmount",
                "\"TotalAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_Order_TotalAmountCalculation",
                "\"TotalAmount\" = \"Subtotal\" - \"DiscountAmount\" + \"DeliveryFee\" + \"TaxAmount\"");

            table.HasCheckConstraint(
                "CK_Order_Status",
                "\"Status\" IN ('Pending', 'Paid', 'Processing', 'Shipped', 'Delivered', 'Cancelled')");
        });
    }
}