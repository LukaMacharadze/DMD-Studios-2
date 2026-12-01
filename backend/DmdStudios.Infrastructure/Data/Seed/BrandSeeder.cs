using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class BrandSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var brands = new List<Brand>
        {
            new Brand
            {
                Name = "DMD Studios",
                Slug = "dmd-studios",
                Description = "Modern and functional furniture.",
                IsActive = true
            },

            new Brand
            {
                Name = "Nordic Living",
                Slug = "nordic-living",
                Description = "Scandinavian-inspired furniture.",
                IsActive = true
            },

            new Brand
            {
                Name = "Urban Home",
                Slug = "urban-home",
                Description = "Contemporary furniture for urban interiors.",
                IsActive = true
            },

            new Brand
            {
                Name = "Forma Design",
                Slug = "forma-design",
                Description = "Minimalist and elegant furniture.",
                IsActive = true
            },

            new Brand
            {
                Name = "Oak & Stone",
                Slug = "oak-and-stone",
                Description = "Furniture inspired by natural materials.",
                IsActive = true
            }
        };

        foreach (var brand in brands)
        {
            var exists = await context.Brands
                .AnyAsync(x => x.Slug == brand.Slug);

            if (!exists)
            {
                context.Brands.Add(brand);
            }
        }

        await context.SaveChangesAsync();
    }
}