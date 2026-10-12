using EfCoreLabs.Data;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab07_Performance
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 07: PERFORMANCE / QUERY SHAPE ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var context = LabDatabase.CreateContext(connectionString);

        var goodQuery = context.Products
            .AsNoTracking()
            .Where(p => p.Price > 50m)
            .OrderBy(p => p.Price)
            .Select(p => new { p.Id, p.Name, p.Price })
            .Take(10);

        Console.WriteLine("Efficient query SQL:\n");
        Console.WriteLine(goodQuery.ToQueryString());

        var result = await goodQuery.ToListAsync();
        Console.WriteLine($"\nRows materialized: {result.Count}");

        var index = context.Model.FindEntityType("EfCoreLabs.Entities.Product")?
            .GetIndexes()
            .FirstOrDefault(i => i.Properties.Any(p => p.Name == "Name"));

        Console.WriteLine($"Product.Name index configured in the EF model: {index is not null}");
        Console.WriteLine("\nChecklist: filter early, project needed columns, avoid unnecessary tracking, paginate, inspect SQL, use useful DB indexes.");
    }
}
