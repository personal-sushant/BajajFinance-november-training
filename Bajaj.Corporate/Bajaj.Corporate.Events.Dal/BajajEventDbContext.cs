using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Dal;

public class BajajEventDbContext : DbContext
{
    public BajajEventDbContext()
    {
    }

    public BajajEventDbContext(DbContextOptions<BajajEventDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EventCategory> EventCategories => Set<EventCategory>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventSession> EventSessions => Set<EventSession>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<EventFeedback> EventFeedbacks => Set<EventFeedback>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { if (!optionsBuilder.IsConfigured) { optionsBuilder.UseSqlServer("Server=SUSHANT96572D4\\SQLEXPRESS;Database=BajajEventManagement;Trusted_Connection=True;TrustServerCertificate=True;"); } }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Every FK is Restrict by default. This avoids SQL Server "multiple cascade paths" errors
        // (Organization / Employee / Event all link to each other). Specific cascades are set below.
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // ---------- Role ----------
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(role => role.RoleId);
            entity.HasIndex(role => role.RoleName).IsUnique();
        });

        // ---------- User ----------
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.UserId);
            entity.HasIndex(user => user.Email).IsUnique();

            entity.HasOne(user => user.Role)
                   .WithMany(role => role.Users)
                  .HasForeignKey(user => user.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Organization ----------
        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasIndex(org => org.Domain).IsUnique();
        });

        // ---------- Department ----------
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasOne(d => d.Organization)
                  .WithMany(o => o.Departments)
                  .HasForeignKey(d => d.OrganizationId);
        });

        // ---------- Employee (1 employee - 1 user) ----------
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.EmployeeCode).IsUnique();

            entity.HasOne(e => e.User)
                  .WithOne()
                  .HasForeignKey<Employee>(e => e.UserId);

            entity.HasOne(e => e.Organization)
                  .WithMany(o => o.Employees)
                  .HasForeignKey(e => e.OrganizationId);

            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Employees)
                  .HasForeignKey(e => e.DepartmentId);
        });

        // ---------- EventCategory ----------
        modelBuilder.Entity<EventCategory>(entity =>
        {
            entity.HasOne(c => c.Organization)
                  .WithMany(o => o.EventCategories)
                  .HasForeignKey(c => c.OrganizationId);
        });

        // ---------- Venue ----------
        modelBuilder.Entity<Venue>(entity =>
        {
            entity.HasOne(v => v.Organization)
                  .WithMany(o => o.Venues)
                  .HasForeignKey(v => v.OrganizationId);
        });

        // ---------- Event ----------
        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Event_EndAfterStart", "[EndDateTime] > [StartDateTime]"));

            entity.HasOne(e => e.Organization)
                  .WithMany(o => o.Events)
                  .HasForeignKey(e => e.OrganizationId);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Events)
                  .HasForeignKey(e => e.CategoryId);

            entity.HasOne(e => e.Venue)
                  .WithMany(v => v.Events)
                  .HasForeignKey(e => e.VenueId);

            entity.HasOne(e => e.Organizer)
                  .WithMany(emp => emp.OrganizedEvents)
                  .HasForeignKey(e => e.OrganizerId);

            entity.HasIndex(e => new { e.VenueId, e.StartDateTime, e.EndDateTime });
        });

        // ---------- EventSession (deleted together with its event) ----------
        modelBuilder.Entity<EventSession>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_EventSession_EndAfterStart", "[EndTime] > [StartTime]"));

            entity.HasOne(s => s.Event)
                  .WithMany(e => e.Sessions)
                  .HasForeignKey(s => s.EventId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- EventRegistration ----------
        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.HasIndex(r => new { r.EventId, r.EmployeeId }).IsUnique();
            entity.HasIndex(r => r.QrCodeToken).IsUnique();

            entity.HasOne(r => r.Event)
                  .WithMany(e => e.Registrations)
                  .HasForeignKey(r => r.EventId);

            entity.HasOne(r => r.Employee)
                  .WithMany(emp => emp.Registrations)
                  .HasForeignKey(r => r.EmployeeId);
        });

        // ---------- EventFeedback ----------
        modelBuilder.Entity<EventFeedback>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_EventFeedback_Rating", "[Rating] BETWEEN 1 AND 5"));
            entity.HasIndex(f => new { f.EventId, f.EmployeeId }).IsUnique();

            entity.HasOne(f => f.Event)
                  .WithMany(e => e.Feedbacks)
                  .HasForeignKey(f => f.EventId);

            entity.HasOne(f => f.Employee)
                  .WithMany(emp => emp.Feedbacks)
                  .HasForeignKey(f => f.EmployeeId);
        });
    }
}
