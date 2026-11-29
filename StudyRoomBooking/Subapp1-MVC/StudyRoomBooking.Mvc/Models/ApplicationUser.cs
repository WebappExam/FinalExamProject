using Microsoft.AspNetCore.Identity;

namespace StudyRoomBooking.Mvc.Models;

// Represents an application user and extends ASP.NET Core Identity.
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string StudyProgram { get; set; } = string.Empty;

    //    // Navigation properties for organized and joined bookings.
    public ICollection<RoomBooking> OrganizedBookings { get; set; } = new List<RoomBooking>();
    public ICollection<BookingParticipant> JoinedBookings { get; set; } = new List<BookingParticipant>();

    // Rooms that this user has marked as favorites.
    public ICollection<FavoriteRoom> FavoriteRooms { get; set; } = new List<FavoriteRoom>();
}