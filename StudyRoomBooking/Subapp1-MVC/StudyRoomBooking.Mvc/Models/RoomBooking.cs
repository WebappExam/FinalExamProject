using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Mvc.Models;

// Represents a room booking for a specified time interval.
public class RoomBooking
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Start Time")]
    public DateTime StartTime { get; set; }

    [Required]
    [Display(Name = "End Time")]
    public DateTime EndTime { get; set; }

    // Optional course name with a maximum of 30 characters.
    [StringLength(30)]
    public string? Course { get; set; }

    [Required]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    // Foreign key and navigation property for the booked room.
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    // Identifies the user who created the booking.
    public string OrganizerId { get; set; } = string.Empty;
    public ApplicationUser Organizer { get; set; } = null!;

    // Number of participants in the booking.
    [Required]
    public int NumberOfParticipants { get; set; } = 1;

    // Navigation property for booking participants.
    public ICollection<BookingParticipant> Participants { get; set; } = new List<BookingParticipant>();
}