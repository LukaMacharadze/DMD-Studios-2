using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DmdStudios.Infrastructure.Configurations;

public class AddressConfiguration
    : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.RecipientName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Street)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.BuildingNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Apartment)
            .HasMaxLength(30);

        builder.Property(x => x.PostalCode)
            .HasMaxLength(20);

        builder.Property(x => x.AdditionalInfo)
            .HasMaxLength(1000);

        builder.Property(x => x.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.HasIndex(x => x.UserId);

        builder.HasIndex(
                x => x.UserId,
                "IX_Address_UserId_IsDefault")
            .IsUnique()
            .HasFilter("\"IsDefault\" = TRUE");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}