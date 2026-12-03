using Microsoft.EntityFrameworkCore;
using EO.Entities;
namespace EO.Dal;

public class FlipkartDbContext:DbContext
{
    public FlipkartDbContext():base()
    {

    }
    public FlipkartDbContext(DbContextOptions<FlipkartDbContext> options) : base(options)
    {

    }
    public DbSet<Category> Categories { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<Shipper> Shippers { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderDetails> OrderDetails { get; set; }

    public DbSet<Invoice> Invoices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=SUSHANT96572D4\\SQLEXPRESS;Database=Flipkart;Trusted_Connection=True;TrustServerCertificate=True;");
           
        }

    }
    
        
}
