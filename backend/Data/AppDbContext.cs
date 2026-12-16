using Microsoft.EntityFrameworkCore;
using EmergencyRequests.Models;

namespace EmergencyRequests.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(e =>
        {
            e.ToTable("tickets");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(20);
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.SiteId).HasColumnName("site_id");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");

            e.HasOne(x => x.Site).WithMany(s => s.Tickets).HasForeignKey(x => x.SiteId);
            e.HasOne(x => x.CreatedByUser).WithMany(u => u.CreatedTickets).HasForeignKey(x => x.CreatedByUserId);
            e.HasOne(x => x.AssigneeUser).WithMany(u => u.AssignedTickets).HasForeignKey(x => x.AssigneeUserId);
        });

        modelBuilder.Entity<Site>(e =>
        {
            e.ToTable("sites");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(50);
            e.Property(x => x.Password).HasColumnName("password");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
            e.Property(x => x.Surname).HasColumnName("surname").HasMaxLength(100);
            e.Property(x => x.Patronymic).HasColumnName("patronymic").HasMaxLength(100);
            e.Property(x => x.Role).HasColumnName("role");
        });
    }
}