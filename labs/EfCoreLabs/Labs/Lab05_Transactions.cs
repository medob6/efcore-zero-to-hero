using EfCoreLabs.Data;
using EfCoreLabs.Entities;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Labs;

public static class Lab05_Transactions
{
    public static async Task RunAsync(string connectionString)
    {
        Console.WriteLine("\n=== LAB 05: TRANSACTIONS ===");
        await LabDatabase.ResetAndSeedAsync(connectionString);

        try
        {
            await using var context = LabDatabase.CreateContext(connectionString);
            await using var transaction = await context.Database.BeginTransactionAsync();

            context.Products.Add(new Product { Name = "Stage One Product", Price = 10m });
            await context.SaveChangesAsync();
            Console.WriteLine("SaveChanges #1 executed inside the transaction.");

            context.Products.Add(new Product { Name = "Stage Two Product", Price = 20m });
            await context.SaveChangesAsync();
            Console.WriteLine("SaveChanges #2 executed inside the same transaction.");

            throw new InvalidOperationException("Simulated failure before CommitAsync().");

#pragma warning disable CS0162
            await transaction.CommitAsync();
#pragma warning restore CS0162
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Failure: {ex.Message}");
            Console.WriteLine("The uncommitted transaction is disposed/rolled back.");
        }

        await using var verification = LabDatabase.CreateContext(connectionString);
        var count = await verification.Products.CountAsync();
        Console.WriteLine($"Products after rollback: {count} (seed count is 3)");
        Console.WriteLine("\nProves: multiple SaveChanges calls can still be one atomic transaction.");
    }
}
