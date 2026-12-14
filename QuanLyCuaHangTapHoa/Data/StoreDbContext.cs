using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTapHoa.Models;

namespace QuanLyCuaHangTapHoa.Data;

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<InventoryDocument> Documents => Set<InventoryDocument>();
    public DbSet<InventoryDocumentLine> DocumentLines => Set<InventoryDocumentLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Code).HasMaxLength(40).IsRequired();
            entity.Property(product => product.Name).HasMaxLength(200).IsRequired();
            entity.Property(product => product.Category).HasMaxLength(100).IsRequired();
            entity.Property(product => product.Unit).HasMaxLength(30).IsRequired();
            entity.Property(product => product.CostPrice).HasPrecision(18, 2);
            entity.Property(product => product.SellingPrice).HasPrecision(18, 2);
            entity.Property(product => product.StockQuantity).HasPrecision(18, 2);
            entity.Property(product => product.ReorderLevel).HasPrecision(18, 2);
            entity.HasIndex(product => product.Code).IsUnique();
            entity.HasIndex(product => product.Name);
        });

        modelBuilder.Entity<InventoryDocument>(entity =>
        {
            entity.HasKey(document => document.Id);
            entity.Property(document => document.Code).HasMaxLength(40).IsRequired();
            entity.Property(document => document.Note).HasMaxLength(1000).IsRequired();
            entity.Property(document => document.TotalAmount).HasPrecision(18, 2);
            entity.HasIndex(document => document.Code).IsUnique();
            entity.HasIndex(document => document.CreatedAt);
            entity.HasMany(document => document.Lines)
                .WithOne()
                .HasForeignKey(line => line.InventoryDocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InventoryDocumentLine>(entity =>
        {
            entity.HasKey(line => new { line.InventoryDocumentId, line.LineNumber });
            entity.Property(line => line.ProductCode).HasMaxLength(40).IsRequired();
            entity.Property(line => line.ProductName).HasMaxLength(200).IsRequired();
            entity.Property(line => line.Unit).HasMaxLength(30).IsRequired();
            entity.Property(line => line.Quantity).HasPrecision(18, 2);
            entity.Property(line => line.UnitPrice).HasPrecision(18, 2);
            entity.Ignore(line => line.LineTotal);
        });
    }
}
