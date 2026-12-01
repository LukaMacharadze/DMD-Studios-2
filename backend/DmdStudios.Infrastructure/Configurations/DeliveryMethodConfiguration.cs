using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class DeliveryMethodConfiguration
    : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(
        EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.EstimatedMinDays)
            .IsRequired();

        builder.Property(x => x.EstimatedMaxDays)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_DeliveryMethod_Price",
                "\"Price\" >= 0");

            table.HasCheckConstraint(
                "CK_DeliveryMethod_EstimatedMinDays",
                "\"EstimatedMinDays\" >= 0");

            table.HasCheckConstraint(
                "CK_DeliveryMethod_EstimatedMaxDays",
                "\"EstimatedMaxDays\" >= \"EstimatedMinDays\"");
        });
    }
}