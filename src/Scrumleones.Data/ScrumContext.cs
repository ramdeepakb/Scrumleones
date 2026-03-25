using Microsoft.EntityFrameworkCore;
using Scrumleones.Data.Entities;

namespace Scrumleones.Data;

public class ScrumContext : DbContext
{
    public DbSet<Vendor> Vendors { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; } = null!;
    public DbSet<PurchaseOrderLine> PurchaseOrderLines { get; set; } = null!;
    public DbSet<Invoice> Invoices { get; set; } = null!;

    public ScrumContext(DbContextOptions<ScrumContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VendorId);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Category).HasMaxLength(100);
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PurchaseOrderId);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.HasOne(e => e.Vendor)
                .WithMany(v => v.PurchaseOrders)
                .HasForeignKey(e => e.VendorId);
        });

        modelBuilder.Entity<PurchaseOrderLine>(entity =>
        {
            entity.HasKey(e => e.LineId);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.PurchaseOrder)
                .WithMany(po => po.Lines)
                .HasForeignKey(e => e.PurchaseOrderId);
            entity.HasOne(e => e.Product)
                .WithMany(p => p.PurchaseOrderLines)
                .HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.HasOne(e => e.PurchaseOrder)
                .WithMany(po => po.Invoices)
                .HasForeignKey(e => e.PurchaseOrderId);
            entity.HasOne(e => e.Vendor)
                .WithMany(v => v.Invoices)
                .HasForeignKey(e => e.VendorId);
        });
    }
}
