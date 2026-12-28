using Microsoft.EntityFrameworkCore;
using StokEnvanter.Starter.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace StokEnvanter.Starter.Data;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : IdentityDbContext<IdentityUser> (options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<StockMovement>()
    .HasOne(sm => sm.Product)
    .WithMany()
    .HasForeignKey(sm => sm.ProductId)
    .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasIndex(product => product.Code)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Demo verilerinin kalıcı ID'leri migration ile birlikte gelir.
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Elektronik" },
            new Category { Id = 2, Name = "Kırtasiye" },
            new Category { Id = 3, Name = "Temizlik" });

        modelBuilder.Entity<Product>().HasData(
            new { Id = 1, Code = "URN-001", Name = "USB-C Kablo", Description = "1 metre bağlantı kablosu", Price = 149.90m, StockQuantity = 20, CategoryId = 1 },
            new { Id = 2, Code = "URN-002", Name = "Klavye", Description = "Kablolu klavye", Price = 499.00m, StockQuantity = 8, CategoryId = 1 },
            new { Id = 3, Code = "URN-003", Name = "Defter", Description = "A5 çizgili defter", Price = 69.50m, StockQuantity = 35, CategoryId = 2 },
            new { Id = 4, Code = "URN-004", Name = "Tükenmez Kalem", Description = "Mavi mürekkepli", Price = 19.90m, StockQuantity = 75, CategoryId = 2 },
            new { Id = 5, Code = "URN-005", Name = "Sıvı Sabun", Description = "500 ml", Price = 89.90m, StockQuantity = 12, CategoryId = 3 },
            new { Id = 6, Code = "URN-006", Name = "Kağıt Havlu", Description = "2'li paket", Price = 54.00m, StockQuantity = 24, CategoryId = 3 });
    }
}
