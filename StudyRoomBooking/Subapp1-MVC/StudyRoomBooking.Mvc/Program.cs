using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.DAL;
using StudyRoomBooking.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register the booking repository for dependency injection.
builder.Services.AddScoped<IRoomBookingRepository, RoomBookingRepository>();

// Register the database context with SQLite.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Connection string 'DefaultConnection' mangler.")
    ));

// Register the location, room and favorite room repositories.
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IFavoriteRoomRepository, FavoriteRoomRepository>();

// Configure Identity services for authentication and role management.
builder.Services.AddStudyRoomIdentity();

// Build the application.
var app = builder.Build();

// Initialize User and Admin roles.
await app.EnsureStudyRoomRolesAsync();

// Display a generic error page outside the development environment.
if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Home/Error");
}

// Seed the database in the development environment.
if (app.Environment.IsDevelopment())
{
     // Create or configure the local demo administrator
    await app.EnsureStudyRoomAdminAsync();
    
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DbInitializer.SeedAsync(db);
}

// Redirect requests to HTTPS and serve static files.
app.UseHttpsRedirection();
app.UseStaticFiles();

// Enable request routing.
app.UseRouting();

// Enable authentication and authorization.
app.UseAuthentication();
app.UseAuthorization();

// Map Razor Pages for the Identity UI.
app.MapRazorPages();

// Set the location overview as the default page.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=RoomLocation}/{action=Index}/{id?}");

app.Run();