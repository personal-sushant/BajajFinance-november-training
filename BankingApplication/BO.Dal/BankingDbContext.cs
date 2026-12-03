using BA.Entities;
using Microsoft.EntityFrameworkCore;

namespace BO.Dal;

public class BankingDbContext : DbContext
{    // Parameterless constructor
    public BankingDbContext() : base()
    {
    }
    public BankingDbContext(
        DbContextOptions<BankingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Address> Addresses { get; set; }

    public DbSet<Branch> Branches { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Account> Accounts { get; set; }

    public DbSet<AccountType> AccountTypes { get; set; }

    public DbSet<BankTransaction> Transactions { get; set; }

    public DbSet<Loan> Loans { get; set; }

    public DbSet<LoanType> LoanTypes { get; set; }

    public DbSet<Card> Cards { get; set; }

    public DbSet<Beneficiary> Beneficiaries { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=SUSHANT96572D4\\SQLEXPRESS;Database=SBI;Trusted_Connection=True;TrustServerCertificate=True;");

        }

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer - Address
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.Address)
            .WithOne(a => a.Customer)
            .HasForeignKey<Address>(a => a.CustomerId);

        // Customer - Account
        modelBuilder.Entity<Account>()
            .HasOne(a => a.Customer)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Account Number
        modelBuilder.Entity<Account>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

        // Unique Customer Username
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Username)
            .IsUnique();

        // Unique Employee Username
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Username)
            .IsUnique();

        // Customer - Loan
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Customer)
            .WithMany(c => c.Loans)
            .HasForeignKey(l => l.CustomerId);

        // Branch - Employee
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Branch)
            .WithMany(b => b.Employees)
            .HasForeignKey(e => e.BranchId);

        // Branch - Account
        modelBuilder.Entity<Account>()
            .HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchId);

        // Account - AccountType
        modelBuilder.Entity<Account>()
            .HasOne(a => a.AccountType)
            .WithMany(at => at.Accounts)
            .HasForeignKey(a => a.AccountTypeId);

        // Source account relationship
        modelBuilder.Entity<BankTransaction>()
            .HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Destination account relationship
        modelBuilder.Entity<BankTransaction>()
            .HasOne(t => t.DestinationAccount)
            .WithMany()
            .HasForeignKey(t => t.DestinationAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Account - Card
        modelBuilder.Entity<Card>()
            .HasOne(c => c.Account)
            .WithMany(a => a.Cards)
            .HasForeignKey(c => c.AccountId);

        // Customer - Beneficiary
        modelBuilder.Entity<Beneficiary>()
            .HasOne(b => b.Customer)
            .WithMany(c => c.Beneficiaries)
            .HasForeignKey(b => b.CustomerId);

        // Decimal precision
        modelBuilder.Entity<Account>()
            .Property(a => a.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.LoanAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.OutstandingAmount)
            .HasPrecision(18, 2);

        // Default value
        modelBuilder.Entity<Account>()
            .Property(a => a.IsActive)
            .HasDefaultValue(true);
    }
}