using EfCoreLabs.Entities;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Data;

public static class LabDatabase
{
    public static LabDbContext CreateContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<LabDbContext>()
            .UseNpgsql(connectionString)
            .EnableSensitiveDataLogging()
            .Options;

        return new LabDbContext(options);
    }

    public static async Task ResetAndSeedAsync(string connectionString)
    {
        await using var context = CreateContext(connectionString);

        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        context.Products.AddRange(
            new Product { Name = "Keyboard", Price = 100m },
            new Product { Name = "Mouse", Price = 40m },
            new Product { Name = "Monitor", Price = 250m });

        var alice = new Customer { Name = "Alice" };
        var bob = new Customer { Name = "Bob" };

        alice.Orders.Add(new Order { Total = 120m });
        alice.Orders.Add(new Order { Total = 80m });
        bob.Orders.Add(new Order { Total = 300m });

        context.Customers.AddRange(alice, bob);
        await context.SaveChangesAsync();
    }
}
