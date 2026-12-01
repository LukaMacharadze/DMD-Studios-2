using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class CategorySeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var categories = new Dictionary<string, string[]>
        {
            ["Living Room"] = new[]
            {
                "Sofas",
                "Armchairs",
                "Coffee Tables",
                "TV Stands"
            },

            ["Bedroom"] = new[]
            {
                "Beds",
                "Wardrobes",
                "Nightstands"
            },

            ["Dining Room"] = new[]
            {
                "Dining Tables",
                "Dining Chairs"
            },

            ["Office"] = new[]
            {
                "Desks",
                "Office Chairs",
                "Bookcases"
            }
        };

        foreach (var item in categories)
        {
            var parent = await CreateCategoryAsync(
                context,
                item.Key,
                null);

            foreach (var childName in item.Value)
            {
                await CreateCategoryAsync(
                    context,
                    childName,
                    parent.Id);
            }
        }
    }

    private static async Task<Category> CreateCategoryAsync(
        ApplicationDbContext context,
        string name,
        int? parentId)
    {
        var slug = name
            .ToLowerInvariant()
            .Replace(" ", "-");

        var existingCategory = await context.Categories
            .FirstOrDefaultAsync(x => x.Slug == slug);

        if (existingCategory is not null)
        {
            return existingCategory;
        }

        var category = new Category
        {
            Name = name,
            Slug = slug,
            ParentId = parentId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        return category;
    }
}