using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis;

namespace StudyRoomBooking.Mvc.Models;

// Represents a physical room on campus.
public class Room
{
    // Unique identifier for the room.
    public int RoomId { get; set; }

    // Validates the length and allowed characters of the room name.
    [Required(ErrorMessage = "Room name is required")]
    [RegularExpression(
        @"^[\p{L}\p{N}. \-]{2,50}",
        ErrorMessage = "Room name must be between 2 and 50 characters and contain only valid characters."
    )]
    [Display(Name = "Room name")]
    public string RoomName { get; set; } = string.Empty;

    // Validates room capacity between 1 and 1000 people.
    [Range(
        1,
        1000,
        ErrorMessage = "Capacity must be between 1 and 1000."
    )]
    [Required]
    public int? Capacity { get; set; }

    // Requires a building name between 2 and 50 characters.
    [StringLength(
        50,
        MinimumLength = 2,
        ErrorMessage = "Building must be between 2 and 50 characters."
    )]
    [Required]
    public string Building { get; set; } = string.Empty;

    // Foreign key and navigation property for the room's location.
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    // Requires a room type between 2 and 50 characters.
    [Required(ErrorMessage = "Skriv romtype")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Romtype må ha mellom 2 og 50 tegn")]
    public string RoomType { get; set; } = string.Empty;

    public string Available { get; set; } = string.Empty;

    // Navigation property for bookings associated with the room.
    public ICollection<RoomBooking> Bookings { get; set; } = new List<RoomBooking>();

    // Users who have marked this room as a favorite.
    public ICollection<FavoriteRoom> FavoritedBy { get; set; } = new List<FavoriteRoom>();
}