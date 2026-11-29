using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Mvc.Models;

// Represents a campus location containing rooms.
public class Location
{
    // Unique identifier for the location.
    public int LocationId { get; set; }

    // Requires a location name between 2 and 50 characters.
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    // Navigation property for rooms associated with the location.
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}