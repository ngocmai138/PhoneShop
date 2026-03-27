using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Models;
using PhoneShop.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace PhoneShop.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Brand> Brands { get; set; } = null!;
    public DbSet<Supplier> Suppliers { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Stock> Stocks { get; set; } = null!;
    public DbSet<Imei> Imeis { get; set; } = null!;
    public DbSet<Import> Imports { get; set; } = null!;
    public DbSet<ImportDetail> ImportDetails { get; set; } = null!;
    public DbSet<InventoryMovement> InventoryMovements { get; set; } = null!;
    public DbSet<WholesaleOrder> WholesaleOrders { get; set; } = null!;
    public DbSet<WholesaleOrderItem> WholesaleOrderItems { get; set; } = null!;
    public DbSet<WholesalePriceTier> WholesalePriceTiers { get; set; } = null!;
    public DbSet<RetailTransaction> RetailTransactions { get; set; } = null!;
    public DbSet<RetailTransactionItem> RetailTransactionItems { get; set; } = null!;
    public DbSet<ReturnRequest> ReturnRequests { get; set; } = null!;
    public DbSet<ReturnItem> ReturnItems { get; set; } = null!;
    public DbSet<Expense> Expenses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users", "dbo");
            entity.Property(u => u.FullName).HasMaxLength(100).HasColumnName("FullName");
            entity.Property(u => u.CreatedAt).HasColumnName("CreatedAt");
        });

        builder.Entity<IdentityRole>(entity =>
        {
            entity.ToTable("Roles", "dbo");
        });

        builder.Entity<IdentityRoleClaim<string>>(entity =>
        {
            entity.ToTable("RoleClaims", "dbo");
        });

        builder.Entity<IdentityUserClaim<string>>(entity =>
        {
            entity.ToTable("UserClaims", "dbo");
        });

        builder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.ToTable("UserLogins", "dbo");
        });

        builder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.ToTable("UserRoles", "dbo");
        });

        builder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.ToTable("UserTokens", "dbo");
        });

        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Brand>(entity =>
        {
            entity.Property(b => b.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(b => b.Name).IsUnique();
        });

        builder.Entity<Supplier>(entity =>
        {
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
        });

        builder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.HasIndex(p => p.SKU).IsUnique().HasFilter("[SKU] IS NOT NULL");
            entity.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Brand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Stock>(entity =>
        {
            entity.HasIndex(s => s.ProductId).IsUnique();
            entity.HasOne(s => s.Product).WithOne(p => p.Stock).HasForeignKey<Stock>(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Imei>(entity =>
        {
            entity.HasIndex(i => i.ImeiNumber).IsUnique();
            entity.Property(i => i.ImeiNumber).IsRequired().HasMaxLength(15);
            entity.HasOne(i => i.Product).WithMany(p => p.Imeis).HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Import>(entity =>
        {
            entity.Property(i => i.InvoiceNumber).HasMaxLength(50);
            entity.HasOne(i => i.Supplier).WithMany(s => s.Imports).HasForeignKey(i => i.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ImportDetail>(entity =>
        {
            entity.HasOne(d => d.Import).WithMany(i => i.Details).HasForeignKey(d => d.ImportId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Product).WithMany(p => p.ImportDetails).HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<InventoryMovement>(entity =>
        {
            entity.HasIndex(m => m.Timestamp);
            entity.HasOne(m => m.Product).WithMany().HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WholesaleOrder>(entity =>
        {
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(100);
        });

        builder.Entity<WholesaleOrderItem>(entity =>
        {
            entity.HasOne(i => i.Order).WithMany(o => o.Items).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WholesalePriceTier>(entity =>
        {
            entity.HasOne(t => t.Product).WithMany().HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(t => new { t.ProductId, t.MinQuantity }).IsUnique();
        });

        builder.Entity<RetailTransaction>(entity =>
        {
            entity.HasIndex(t => t.TransactionNumber).IsUnique();
            entity.Property(t => t.TransactionNumber).IsRequired().HasMaxLength(50);
        });

        builder.Entity<RetailTransactionItem>(entity =>
        {
            entity.HasOne(i => i.Transaction).WithMany(t => t.Items).HasForeignKey(i => i.TransactionId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Imei).WithMany().HasForeignKey(i => i.ImeiId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ReturnRequest>(entity =>
        {
            entity.HasIndex(r => r.ReturnNumber).IsUnique();
            entity.Property(r => r.ReturnNumber).IsRequired().HasMaxLength(50);
            entity.HasOne(r => r.RetailTransaction).WithMany().HasForeignKey(r => r.RetailTransactionId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(r => r.WholesaleOrder).WithMany().HasForeignKey(r => r.WholesaleOrderId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ReturnItem>(entity =>
        {
            entity.HasOne(i => i.Return).WithMany(r => r.Items).HasForeignKey(i => i.ReturnId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Imei).WithMany().HasForeignKey(i => i.ImeiId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Expense>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(19,4)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
        });
    }
}
