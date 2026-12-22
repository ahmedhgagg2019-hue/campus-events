using CampusEvents.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<IEventService, EfEventService>();
builder.Services.AddScoped<IAccountService, IdentityAccountService>();

builder.Services.AddRazorPages(options =>
{
    // Hiding a link is NOT authorization, so we protect whole folders on the server.
    options.Conventions.AuthorizeFolder("/Student", "StudentOnly");
    options.Conventions.AuthorizeFolder("/Organizer", "OrganizerOrAdmin");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AuthorizePage("/Account/Profile");
});

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("StudentOnly", p => p.RequireRole("Student"));
    o.AddPolicy("OrganizerOrAdmin", p => p.RequireRole("Organizer", "Administrator"));
    o.AddPolicy("AdminOnly", p => p.RequireRole("Administrator"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await DbSeeder.SeedAsync(scope.ServiceProvider);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");   // no stack traces for users
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();