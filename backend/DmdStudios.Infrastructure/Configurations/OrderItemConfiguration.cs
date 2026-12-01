using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class OrderItemConfiguration
    : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderId)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.ProductName)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.ProductSku)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.DiscountAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.TotalPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_OrderItem_Quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_OrderItem_UnitPrice",
                "\"UnitPrice\" >= 0");

            table.HasCheckConstraint(
                "CK_OrderItem_DiscountAmount",
                "\"DiscountAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_OrderItem_TotalPrice",
                "\"TotalPrice\" >= 0");

            table.HasCheckConstraint(
                "CK_OrderItem_MaxDiscount",
                "\"DiscountAmount\" <= \"UnitPrice\" * \"Quantity\"");

            table.HasCheckConstraint(
                "CK_OrderItem_TotalPriceCalculation",
                "\"TotalPrice\" = \"UnitPrice\" * \"Quantity\" - \"DiscountAmount\"");
        });

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}