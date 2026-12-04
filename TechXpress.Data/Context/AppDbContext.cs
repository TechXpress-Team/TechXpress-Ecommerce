using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechXpress.Data.Constants;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Context;

/// <summary>
/// Entity Framework Core DbContext for TechXpress.
/// Combines ASP.NET Core Identity tables with all e-commerce domain tables.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ProcessedStripeEvent> ProcessedStripeEvents => Set<ProcessedStripeEvent>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ApplicationUser constraints
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.PhoneNumber).HasMaxLength(20);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // Category constraints & unique index
        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // Product constraints, indexes & restricted category delete
        builder.Entity<Product>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0");
                t.HasCheckConstraint("CK_Products_StockQuantity", "[StockQuantity] >= 0");
            });

            entity.Property(p => p.IsActive).HasDefaultValue(true);
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(p => p.CategoryId);
            entity.HasIndex(p => p.Name);
            entity.HasIndex(p => p.Price);
            entity.HasIndex(p => p.Brand);

            // Prevent deleting a Category if it still has products
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Promotion constraints & unique code
        builder.Entity<Promotion>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Promotions_DiscountValue", "[DiscountValue] > 0");
            });

            entity.Property(p => p.IsActive).HasDefaultValue(true);
            entity.HasIndex(p => p.Code).IsUnique();
        });

        // Order configuration & relationships
        builder.Entity<Order>(entity =>
        {
            entity.Property(o => o.OrderDate).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(o => o.OrderStatus).HasDefaultValue(AppConstants.OrderStatuses.Pending);
            entity.Property(o => o.PaymentStatus).HasDefaultValue(AppConstants.PaymentStatuses.Unpaid);

            entity.HasIndex(o => o.UserId);

            entity.HasOne(o => o.User)
                  .WithMany(u => u.Orders)
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Promotion)
                  .WithMany(p => p.Orders)
                  .HasForeignKey(o => o.PromotionId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // OrderDetail configuration & referential integrity
        builder.Entity<OrderDetail>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_OrderDetails_Quantity", "[Quantity] > 0");
            });

            entity.HasIndex(od => od.OrderId);

            // Deleting an Order cascades to its OrderDetails
            entity.HasOne(od => od.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(od => od.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Prevent hard-deleting a Product that appears in past OrderDetails
            entity.HasOne(od => od.Product)
                  .WithMany(p => p.OrderDetails)
                  .HasForeignKey(od => od.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment configuration
        builder.Entity<Payment>(entity =>
        {
            entity.HasIndex(p => p.StripePaymentIntentId).IsUnique();

            entity.HasOne(p => p.Order)
                  .WithMany(o => o.Payments)
                  .HasForeignKey(p => p.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ContactMessage configuration
        builder.Entity<ContactMessage>(entity =>
        {
            entity.HasOne(m => m.User)
                  .WithMany(u => u.ContactMessages)
                  .HasForeignKey(m => m.UserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Feedback configuration
        builder.Entity<Feedback>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Feedbacks_Rating", "[Rating] BETWEEN 1 AND 5");
            });

            entity.HasOne(f => f.User)
                  .WithMany(u => u.Feedbacks)
                  .HasForeignKey(f => f.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
