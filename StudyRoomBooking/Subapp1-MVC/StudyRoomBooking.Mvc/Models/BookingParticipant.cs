namespace StudyRoomBooking.Mvc.Models;

// Represents the many-to-many relationship between users and room bookings.
public class BookingParticipant
{
    public int Id { get; set; }

    // Foreign key and navigation property for the associated booking.
    public int RoomBookingId { get; set; }
    public RoomBooking RoomBooking { get; set; } = null!;

    // Foreign key and navigation property for the participating user.
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    // Number of participants associated with this booking entry.
    public int BookingParticipants { get; set; }
}