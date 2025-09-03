using System.Text.Json;
using LinkDev.Talabat.Domain.Contracts;
using LinkDev.Talabat.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data;

public class StoreContextInitializer(StoreContext dbContext) : IStoreContextInitializer
{
    private const string SeedsFolder = "../LinkDev.Talabat.Infrastructure.Persistence/Data/DataSeeding";

    public async Task InitializeAsync()
    {
        var isFoundPendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).Any();
        if (isFoundPendingMigrations)
            await dbContext.Database.MigrateAsync();
    }

    public async Task SeedAsync()
    {
        if (!dbContext.Brands.Any())
        {
            var brandsText =
                await File.ReadAllTextAsync($"{SeedsFolder}/brands.json");

            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsText);

            if (brands?.Count > 0)
                await dbContext.Brands.AddRangeAsync(brands);
        }

        if (!dbContext.Categories.Any())
        {
            var categoriesText =
                await File.ReadAllTextAsync($"{SeedsFolder}/categories.json");

            var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesText);

            if (categories?.Count > 0)
                await dbContext.Categories.AddRangeAsync(categories);
        }

        if (!dbContext.Products.Any())
        {
            var productsText =
                await File.ReadAllTextAsync($"{SeedsFolder}/products.json");

            var products = JsonSerializer.Deserialize<List<Product>>(productsText);

            if (products?.Count > 0)
                await dbContext.Products.AddRangeAsync(products);
        }

        await dbContext.SaveChangesAsync();
    }
}