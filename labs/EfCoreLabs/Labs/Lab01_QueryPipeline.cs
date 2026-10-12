using EfCoreLabs.Data;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab01_QueryPipeline
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 01: QUERY PIPELINE ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var context = LabDatabase.CreateContext(connectionString);

        var query = context.Products
            .Where(p => p.Price > 50m)
            .OrderBy(p => p.Price)
            .Select(p => new { p.Id, p.Name, p.Price });

        Console.WriteLine("Query built. PostgreSQL has not been asked for the result yet.");
        Console.WriteLine("\nGenerated SQL:\n");
        Console.WriteLine(query.ToQueryString());

        var result = await query.ToListAsync();

        Console.WriteLine("\nMaterialized result:");
        foreach (var item in result)
            Console.WriteLine($"{item.Id}: {item.Name} - {item.Price}");

        Console.WriteLine("\nProves: Where/OrderBy/Select compose IQueryable; ToListAsync executes and materializes.");
    }
}
