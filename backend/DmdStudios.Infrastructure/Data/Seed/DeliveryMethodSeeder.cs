using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class DeliveryMethodSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var deliveryMethods = new List<DeliveryMethod>
        {
            new DeliveryMethod
            {
                Name = "Self Pickup",
                Description = "Pick up your order from our showroom.",
                Price = 0m,
                EstimatedMinDays = 0,
                EstimatedMaxDays = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },

            new DeliveryMethod
            {
                Name = "Standard Delivery",
                Description = "Standard delivery within Tbilisi.",
                Price = 30m,
                EstimatedMinDays = 2,
                EstimatedMaxDays = 4,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },

            new DeliveryMethod
            {
                Name = "Express Delivery",
                Description = "Next-day delivery within Tbilisi.",
                Price = 60m,
                EstimatedMinDays = 1,
                EstimatedMaxDays = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },

            new DeliveryMethod
            {
                Name = "Regional Delivery",
                Description = "Delivery to regions across Georgia.",
                Price = 100m,
                EstimatedMinDays = 3,
                EstimatedMaxDays = 7,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        foreach (var deliveryMethod in deliveryMethods)
        {
            var exists = await context.DeliveryMethods
                .AnyAsync(x => x.Name == deliveryMethod.Name);

            if (!exists)
            {
                context.DeliveryMethods.Add(deliveryMethod);
            }
        }

        await context.SaveChangesAsync();
    }
}