using EfCoreLabs.Data;
using EfCoreLabs.Entities;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab04_Relationships
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 04: RELATIONSHIPS + FIXUP ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var context = LabDatabase.CreateContext(connectionString);

        var alice = await context.Customers
            .Include(c => c.Orders)
            .FirstAsync(c => c.Name == "Alice");

        var newOrder = new Order { Total = 55m };
        newOrder.Customer = alice;

        context.Orders.Add(newOrder);
        context.ChangeTracker.DetectChanges();

        Console.WriteLine($"Navigation assigned to: {newOrder.Customer.Name}");
        Console.WriteLine($"FK synchronized to CustomerId: {newOrder.CustomerId}");
        Console.WriteLine($"Inverse collection contains order: {alice.Orders.Contains(newOrder)}");

        await context.SaveChangesAsync();

        var fkOnlyOrder = new Order { CustomerId = alice.Id, Total = 99m };
        context.Orders.Add(fkOnlyOrder);
        await context.SaveChangesAsync();

        Console.WriteLine("A relationship can also be created with only a known FK; the Customer need not be queried first.");
    }
}
