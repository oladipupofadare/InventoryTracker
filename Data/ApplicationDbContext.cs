using InventoryTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryTracker.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<InventoryTransaction> InventoryTransactions =>
        Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(product => product.Sku)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(product => product.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryTransaction>()
            .Property(transaction => transaction.TransactionType)
            .HasConversion<string>();

        modelBuilder.Entity<InventoryTransaction>()
            .HasOne(transaction => transaction.Product)
            .WithMany(product => product.Transactions)
            .HasForeignKey(transaction => transaction.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}