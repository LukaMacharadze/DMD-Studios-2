using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class ColorSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var colors = new List<Color>
        {
            new Color
            {
                Name = "White",
                HexCode = "#FFFFFF",
                IsActive = true
            },

            new Color
            {
                Name = "Black",
                HexCode = "#000000",
                IsActive = true
            },

            new Color
            {
                Name = "Gray",
                HexCode = "#808080",
                IsActive = true
            },

            new Color
            {
                Name = "Beige",
                HexCode = "#F5F5DC",
                IsActive = true
            },

            new Color
            {
                Name = "Brown",
                HexCode = "#795548",
                IsActive = true
            },

            new Color
            {
                Name = "Oak",
                HexCode = "#C19A6B",
                IsActive = true
            },

            new Color
            {
                Name = "Walnut",
                HexCode = "#5D432C",
                IsActive = true
            },

            new Color
            {
                Name = "Dark Blue",
                HexCode = "#1B365D",
                IsActive = true
            },

            new Color
            {
                Name = "Olive Green",
                HexCode = "#808000",
                IsActive = true
            },

            new Color
            {
                Name = "Cream",
                HexCode = "#FFFDD0",
                IsActive = true
            },

            new Color
            {
                Name = "Terracotta",
                HexCode = "#E2725B",
                IsActive = true
            },

            new Color
            {
                Name = "Anthracite",
                HexCode = "#383E42",
                IsActive = true
            }
        };

        foreach (var color in colors)
        {
            var exists = await context.Colors
                .AnyAsync(x => x.Name == color.Name);

            if (!exists)
            {
                context.Colors.Add(color);
            }
        }

        await context.SaveChangesAsync();
    }
}