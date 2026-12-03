using amazon.domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace amazon.dal;

public class AmazonDbContext:DbContext
{
    public AmazonDbContext()
    {
        
    }
    public AmazonDbContext(DbContextOptions<AmazonDbContext> options):base(options)
    {
        
    }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Cart> Carts { get; set; }

    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=SUSHANT96572D4\\SQLEXPRESS;Database=AmazonDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==============================
        // CATEGORY CONFIGURATION
        // ==============================

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(200);

            // One Category has Many Products
            entity.HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });


        // ==============================
        // PRODUCT CONFIGURATION
        // ==============================

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.UnitPrice)
                .IsRequired()
                .HasColumnType("float");

            entity.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(p => p.ManufacturingDate)
                .IsRequired();

            entity.Property(p => p.MadeIn)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.ShoeType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.Gender)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(p => p.WarrantyPeriod)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.ReturnPolicy)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Quantity)
                .IsRequired();

            entity.Property(p => p.Discount)
                .HasDefaultValue(0);

            entity.Property(p => p.Picture)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(p => p.CategoryId)
                .IsRequired();

            // Many Products belong to One Category
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);
            entity.Property(o => o.UserId).HasMaxLength(450).IsRequired();
            entity.Property(o => o.CustomerEmail).HasMaxLength(256).IsRequired();
            entity.Property(o => o.Status).HasMaxLength(32).IsRequired();
            entity.Property(o => o.DeliveryStatus).HasMaxLength(32).IsRequired();
            entity.Property(o => o.RazorpayOrderId).HasMaxLength(100).IsRequired();
            entity.Property(o => o.RazorpayPaymentId).HasMaxLength(100).IsRequired();
            entity.Property(o => o.BillingName).HasMaxLength(100).IsRequired();
            entity.Property(o => o.BillingAddress).HasMaxLength(500).IsRequired();
            entity.Property(o => o.BillingCity).HasMaxLength(100).IsRequired();
            entity.Property(o => o.BillingState).HasMaxLength(100).IsRequired();
            entity.Property(o => o.BillingPostalCode).HasMaxLength(20).IsRequired();
            entity.Property(o => o.Subtotal).HasPrecision(18, 2);
            entity.Property(o => o.Cgst).HasPrecision(18, 2);
            entity.Property(o => o.Sgst).HasPrecision(18, 2);
            entity.Property(o => o.Total).HasPrecision(18, 2);
            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.OrderItemId);
            entity.Property(i => i.ProductName).HasMaxLength(200).IsRequired();
            entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
            entity.Property(i => i.DiscountPercent).HasPrecision(5, 2);
            entity.Property(i => i.LineTotal).HasPrecision(18, 2);
        });
    }
}
