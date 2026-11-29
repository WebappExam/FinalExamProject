using System.ComponentModel.DataAnnotations;
using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.viewModel;

public class RoomCreateViewModel
{
    // Identifies the location where the room will be created.
    [Range(1, int.MaxValue, ErrorMessage = "Velg en lokasjon")]
    public int LocationId { get; set; }

    // Requires a room name between 2 and 50 characters.
    [Required(ErrorMessage = "Skriv romnavn")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Romnavn må ha mellom 2 og 50 tegn")]
    public string RoomName { get; set; } = string.Empty;

    // Validates room capacity between 1 and 1000 people.
    [Required(ErrorMessage = "Skriv antall personer rommet skal ha plass til")]
    [Range(1, 1000, ErrorMessage = "Antall personer må være mellom 1 og 1000")]
    public int? Capacity { get; set; }

    [Required(ErrorMessage = "Skriv byggnavn")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Byggnavn må ha mellom 2 og 50 tegn")]
    public string Building { get; set; } = string.Empty;

    // Requires a room type between 2 and 50 characters.
    [Required(ErrorMessage = "Skriv romtype")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Romtype må ha mellom 2 og 50 tegn")]
    public string RoomType { get; set; } = string.Empty;

    public string Available { get; set; } = string.Empty;
}