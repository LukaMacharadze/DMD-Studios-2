using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class PromotionConfiguration
    : IEntityTypeConfiguration<Promotion>
{
    public void Configure(
        EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired(false);

        builder.Property(x => x.DiscountPercentage)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.EndDate)
            .IsRequired();

        builder.Property(x => x.BannerUrl)
            .HasMaxLength(2048)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.HasIndex(x => new
        {
            x.IsActive,
            x.StartDate,
            x.EndDate
        });

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Promotion_DiscountPercentage",
                "\"DiscountPercentage\" > 0 AND " +
                "\"DiscountPercentage\" <= 100");

            table.HasCheckConstraint(
                "CK_Promotion_DateRange",
                "\"EndDate\" > \"StartDate\"");
        });
    }
}