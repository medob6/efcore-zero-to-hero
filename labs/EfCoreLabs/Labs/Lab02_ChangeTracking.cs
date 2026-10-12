using EfCoreLabs.Data;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab02_ChangeTracking
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 02: CHANGE TRACKING ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var context = LabDatabase.CreateContext(connectionString);
        var product = await context.Products.FirstAsync();

        Console.WriteLine($"After query: {context.Entry(product).State}");

        product.Price += 10m;
        context.ChangeTracker.DetectChanges();
        Console.WriteLine($"After modification + DetectChanges: {context.Entry(product).State}");

        await context.SaveChangesAsync();
        Console.WriteLine($"After SaveChanges: {context.Entry(product).State}");

        context.Products.Remove(product);
        Console.WriteLine($"After Remove: {context.Entry(product).State}");

        await context.SaveChangesAsync();
        Console.WriteLine($"After delete SaveChanges: {context.Entry(product).State}");

        Console.WriteLine("\nLifecycle shown: Unchanged → Modified → Unchanged → Deleted → Detached.");
    }
}
