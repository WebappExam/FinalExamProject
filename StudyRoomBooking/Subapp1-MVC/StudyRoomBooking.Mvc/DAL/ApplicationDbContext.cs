using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

// Database context for application entities and ASP.NET Core Identity.
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Location> Locations { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomBooking> RoomBooking { get; set; }

    public DbSet<BookingParticipant> RoomBookingParticipants { get; set; }

    public DbSet<FavoriteRoom> FavoriteRooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // A user can mark a particular room as a favorite only once.
        modelBuilder.Entity<FavoriteRoom>()
            .HasKey(favorite => new
            {
                favorite.UserId,
                favorite.RoomId
            });

        modelBuilder.Entity<FavoriteRoom>()
            .HasOne(favorite => favorite.User)
            .WithMany(user => user.FavoriteRooms)
            .HasForeignKey(favorite => favorite.UserId);

        modelBuilder.Entity<FavoriteRoom>()
            .HasOne(favorite => favorite.Room)
            .WithMany(room => room.FavoritedBy)
            .HasForeignKey(favorite => favorite.RoomId);
    }
}

