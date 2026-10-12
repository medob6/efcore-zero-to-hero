using GameHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameHub.Infrastructure.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Username).IsRequired().HasMaxLength(50);
        builder.HasIndex(p => p.Username).IsUnique();
        builder.Property(p => p.Version).IsConcurrencyToken();
    }
}
