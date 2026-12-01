using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class MaterialSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var materials = new List<Material>
        {
            new Material
            {
                Name = "Solid Wood",
                Description = "Natural solid wood.",
                IsActive = true
            },

            new Material
            {
                Name = "MDF",
                Description = "Medium-density fibreboard.",
                IsActive = true
            },

            new Material
            {
                Name = "Metal",
                Description = "Durable metal construction.",
                IsActive = true
            },

            new Material
            {
                Name = "Glass",
                Description = "Decorative and functional glass.",
                IsActive = true
            },

            new Material
            {
                Name = "Leather",
                Description = "Natural leather upholstery.",
                IsActive = true
            },

            new Material
            {
                Name = "Fabric",
                Description = "Textile upholstery material.",
                IsActive = true
            },

            new Material
            {
                Name = "Velvet",
                Description = "Soft velvet upholstery.",
                IsActive = true
            },

            new Material
            {
                Name = "Plastic",
                Description = "Lightweight synthetic material.",
                IsActive = true
            },

            new Material
            {
                Name = "Marble",
                Description = "Natural decorative stone.",
                IsActive = true
            },

            new Material
            {
                Name = "Plywood",
                Description = "Engineered layered wood.",
                IsActive = true
            }
        };

        foreach (var material in materials)
        {
            var exists = await context.Materials
                .AnyAsync(x => x.Name == material.Name);

            if (!exists)
            {
                context.Materials.Add(material);
            }
        }

        await context.SaveChangesAsync();
    }
}