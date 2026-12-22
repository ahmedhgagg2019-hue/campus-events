using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventRegistration> EventRegistrations { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Event>().HasOne(e => e.Category).WithMany()
            .HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Event>().HasOne(e => e.Organizer).WithMany()
            .HasForeignKey(e => e.OrganizerId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<EventRegistration>().HasIndex(r => new { r.EventId, r.StudentId }).IsUnique();
        b.Entity<EventRegistration>().HasOne(r => r.Student).WithMany()
            .HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Attendance>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(a => a.RecordedBy).OnDelete(DeleteBehavior.Restrict);
    }
}