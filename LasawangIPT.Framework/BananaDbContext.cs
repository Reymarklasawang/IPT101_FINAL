using LasawangIPT.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LasawangIPT.Framework;

public class BananaDbContext : DbContext
{
    public BananaDbContext(DbContextOptions<BananaDbContext> options) : base(options)
    {
    }

    public DbSet<Banana> Bananas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Banana>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Variety).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.Origin).HasMaxLength(100);
        });
    }
}
