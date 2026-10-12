using EfCoreLabs.Entities;
using Microsoft.EntityFrameworkCore;

namespace EfCoreLabs.Data;

public class LabDbContext(DbContextOptions<LabDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(builder =>
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.Property(p => p.Version).IsConcurrencyToken();
            builder.HasIndex(p => p.Name);
        });

        modelBuilder.Entity<Customer>(builder =>
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>()
            .Property(o => o.Total)
            .HasPrecision(18, 2);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Product>()
                     .Where(e => e.State == EntityState.Modified))
        {
            entry.Property(p => p.Version).CurrentValue = Guid.NewGuid();
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
