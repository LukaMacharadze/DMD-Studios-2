using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class PromotionProductConfiguration
    : IEntityTypeConfiguration<PromotionProduct>
{
    public void Configure(
        EntityTypeBuilder<PromotionProduct> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PromotionId)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.PromotionId,
            x.ProductId
        })
        .IsUnique();

        builder.HasIndex(x => x.ProductId);

        builder.HasOne<Promotion>()
            .WithMany()
            .HasForeignKey(x => x.PromotionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}