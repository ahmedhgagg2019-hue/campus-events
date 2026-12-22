using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();

        if (db.Database.GetMigrations().Any()) db.Database.Migrate();
        else db.Database.EnsureCreated();

        foreach (var role in new[] { Roles.Student, Roles.Organizer, Roles.Admin })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));

        await AddUser(users, "admin@campus.edu", "Admin User", "Admin@123", Roles.Admin);
        var organizer = await AddUser(users, "org@campus.edu", "Sara Organizer", "Org@123", Roles.Organizer);
        await AddUser(users, "student@campus.edu", "Omar Student", "Student@123", Roles.Student);

        if (db.Categories.Any()) return;
        var tech = new Category { Name = "Technology", Description = "Coding, AI and engineering workshops" };
        var career = new Category { Name = "Career", Description = "CV clinics, interviews and career fairs" };
        var arts = new Category { Name = "Arts & Culture", Description = "Music, theatre and design" };
        var sports = new Category { Name = "Sports", Description = "Tournaments and fitness sessions" };
        db.Categories.AddRange(tech, career, arts, sports);

        Event Make(string title, Category cat, string venue, int days, int capacity, EventStatus status = EventStatus.Published)
        {
            var start = DateTime.Today.AddDays(days).AddHours(10);
            return new Event
            {
                Title = title, Category = cat, Venue = venue, OrganizerId = organizer.Id, Status = status,
                Description = $"Join us for {title}. A hands-on session for university students of all levels.",
                Requirements = "Student ID card.", Capacity = capacity,
                StartDate = start, EndDate = start.AddHours(3), RegistrationDeadline = start.AddDays(-1)
            };
        }

        db.Events.AddRange(
            Make("ASP.NET Core Razor Pages Workshop", tech, "Lab 3", 5, 30),
            Make("SQL Server for Beginners", tech, "Lab 1", 11, 2),
            Make("CV & LinkedIn Clinic", career, "Career Center", 3, 25),
            Make("Annual Career Fair", career, "Main Auditorium", 20, 300),
            Make("Open Mic Night", arts, "Student Theatre", 7, 80),
            Make("Inter-Faculty Football Cup", sports, "University Stadium", 15, 200),
            Make("Hackathon 2027", tech, "Innovation Hub", 40, 100, EventStatus.Draft));
        db.SaveChanges();
    }

    private static async Task<ApplicationUser> AddUser(UserManager<ApplicationUser> users, string email, string name, string password, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user != null) return user;
        user = new ApplicationUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true };
        await users.CreateAsync(user, password);
        await users.AddToRoleAsync(user, role);
        return user;
    }
}
