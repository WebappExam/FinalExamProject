using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace StudyRoomBooking.Mvc.viewModel;

public class RoomBookingCreateViewModel
{
    // Identifies the room to be booked.
    [Range(1, int.MaxValue, ErrorMessage = "Velg et rom.")]
    public int RoomId { get; set; }

    // Room name displayed in the booking form.
    public string RoomName { get; set; } = string.Empty;

    // Both start and end time are required.
    [Required(ErrorMessage = "Starttidspunkt er påkrevd.")]
    public DateTime? StartTime { get; set; }

    [Required(ErrorMessage = "Sluttidspunkt er påkrevd.")]
    public DateTime? EndTime { get; set; }

    // Number of participants in the booking.
    [Range(1, 1000, ErrorMessage = "Number of participants must be at least 1")]
    public int NumberOfParticipants { get; set; } = 1;

    // Optional course name with a maximum of 30 characters.
    [StringLength(30, ErrorMessage = "Kursnavn kan ikke være lengre enn 30 tegn.")]
    public string? Course { get; set; }

    // Required description with a maximum of 200 characters.
    [Required(ErrorMessage = "Skriv inn en beskrivelse")]
    [StringLength(200, ErrorMessage = "Kommentar kan ikke være lengre enn 200 tegn.")]
    public string Description { get; set; } = string.Empty;
}
