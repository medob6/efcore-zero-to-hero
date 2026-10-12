using EfCoreLabs.Data;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab06_Concurrency
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 06: OPTIMISTIC CONCURRENCY ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var userAContext = LabDatabase.CreateContext(connectionString);
        await using var userBContext = LabDatabase.CreateContext(connectionString);

        var userAProduct = await userAContext.Products.FirstAsync(p => p.Name == "Keyboard");
        var userBProduct = await userBContext.Products.FirstAsync(p => p.Name == "Keyboard");

        Console.WriteLine($"Both users read version {userAProduct.Version}");

        userAProduct.Price = 120m;
        await userAContext.SaveChangesAsync();
        Console.WriteLine($"User A saved 120 with new version {userAProduct.Version}");

        userBProduct.Price = 150m;

        try
        {
            await userBContext.SaveChangesAsync();
            Console.WriteLine("Unexpected: User B overwrote the value.");
        }
        catch (DbUpdateConcurrencyException)
        {
            Console.WriteLine("DbUpdateConcurrencyException: User B tried to save a stale version.");
        }

        Console.WriteLine("\nProves: a concurrency token detects lost-update scenarios; it is different from transaction atomicity.");
    }
}
