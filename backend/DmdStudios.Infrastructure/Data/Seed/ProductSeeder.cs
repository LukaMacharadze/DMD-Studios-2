using DmdStudios.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class ProductSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        var products = new[]
        {
            new ProductSeedData(
                "Nordic Sofa",
                "nordic-sofa",
                "DMD-SOF-001",
                "Modern three-seat Scandinavian sofa.",
                1499m,
                "sofas",
                "nordic-living",
                "Fabric",
                "Beige",
                12,
                true),

            new ProductSeedData(
                "Velvet Armchair",
                "velvet-armchair",
                "DMD-ARM-001",
                "Comfortable armchair with velvet upholstery.",
                649m,
                "armchairs",
                "forma-design",
                "Velvet",
                "Olive Green",
                8,
                true),

            new ProductSeedData(
                "Oak Coffee Table",
                "oak-coffee-table",
                "DMD-TBL-001",
                "Minimalist coffee table made from solid wood.",
                349m,
                "coffee-tables",
                "oak-and-stone",
                "Solid Wood",
                "Oak",
                20,
                false),

            new ProductSeedData(
                "Modern King Bed",
                "modern-king-bed",
                "DMD-BED-001",
                "Modern king-size bed with fabric upholstery.",
                1899m,
                "beds",
                "dmd-studios",
                "Fabric",
                "Gray",
                6,
                true),

            new ProductSeedData(
                "Minimalist Wardrobe",
                "minimalist-wardrobe",
                "DMD-WRD-001",
                "Spacious wardrobe with a minimalist design.",
                1299m,
                "wardrobes",
                "urban-home",
                "MDF",
                "White",
                5,
                false),

            new ProductSeedData(
                "Marble Dining Table",
                "marble-dining-table",
                "DMD-DIN-001",
                "Elegant dining table with a marble surface.",
                1599m,
                "dining-tables",
                "oak-and-stone",
                "Marble",
                "Cream",
                7,
                true),

            new ProductSeedData(
                "Classic Dining Chair",
                "classic-dining-chair",
                "DMD-CHR-001",
                "Classic wooden dining chair.",
                249m,
                "dining-chairs",
                "nordic-living",
                "Solid Wood",
                "Walnut",
                30,
                false),

            new ProductSeedData(
                "Executive Desk",
                "executive-desk",
                "DMD-DSK-001",
                "Functional executive desk for modern offices.",
                899m,
                "desks",
                "urban-home",
                "MDF",
                "Anthracite",
                10,
                false)
        };

        foreach (var item in products)
        {
            var exists = await context.Products
                .AnyAsync(x => x.SKU == item.SKU);

            if (exists)
            {
                continue;
            }

            var category = await context.Categories
                .SingleAsync(x => x.Slug == item.CategorySlug);

            var brand = await context.Brands
                .SingleAsync(x => x.Slug == item.BrandSlug);

            var material = await context.Materials
                .SingleAsync(x => x.Name == item.MaterialName);

            var color = await context.Colors
                .SingleAsync(x => x.Name == item.ColorName);

            var product = new Product
            {
                Name = item.Name,
                Slug = item.Slug,
                SKU = item.SKU,
                Description = item.Description,
                Price = item.Price,

                CategoryId = category.Id,
                BrandId = brand.Id,
                MaterialId = material.Id,
                ColorId = color.Id,

                IsActive = true,
                IsFeatured = item.IsFeatured,
                CreatedAt = DateTime.UtcNow
            };

            context.Products.Add(product);

            await context.SaveChangesAsync();

            var inventory = new Inventory
            {
                ProductId = product.Id,
                Quantity = item.StockQuantity,
                MinimumStock = 3,
                UpdatedAt = DateTime.UtcNow
            };

            context.Inventories.Add(inventory);

            await context.SaveChangesAsync();
        }
    }

    private sealed record ProductSeedData(
        string Name,
        string Slug,
        string SKU,
        string Description,
        decimal Price,
        string CategorySlug,
        string BrandSlug,
        string MaterialName,
        string ColorName,
        int StockQuantity,
        bool IsFeatured);
}