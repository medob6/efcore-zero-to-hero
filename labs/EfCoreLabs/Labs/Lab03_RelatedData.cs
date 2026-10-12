using EfCoreLabs.Data;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab03_RelatedData
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 03: RELATED DATA ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        await using var context = LabDatabase.CreateContext(connectionString);

        var eager = await context.Customers
            .Include(c => c.Orders)
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();

        Console.WriteLine($"Eager loading: first customer has {eager[0].Orders.Count} orders.");

        var customer = await context.Customers.FirstAsync();
        await context.Entry(customer).Collection(c => c.Orders).LoadAsync();
        Console.WriteLine($"Explicit loading: {customer.Name} now has {customer.Orders.Count} loaded orders.");

        var projection = await context.Customers
            .AsNoTracking()
            .Select(c => new
            {
                c.Name,
                OrderCount = c.Orders.Count(),
                TotalSpent = c.Orders.Sum(o => o.Total)
            })
            .ToListAsync();

        Console.WriteLine("Projection:");
        foreach (var row in projection)
            Console.WriteLine($"{row.Name}: {row.OrderCount} orders, total {row.TotalSpent}");

        Console.WriteLine("\nN+1 warning: lazy-loading each customer's Orders inside a loop could issue 1 + N queries.");
    }
}
