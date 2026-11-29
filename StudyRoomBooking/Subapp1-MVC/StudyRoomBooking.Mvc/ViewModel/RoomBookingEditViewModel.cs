
using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Mvc.viewModel;

public class RoomBookingEditViewModel
{
    // Identifies the booking being edited.
    public int Id { get; set; }

    // Identifies the room associated with the booking.
    public int RoomId { get; set; }

    // Room name displayed in the booking form.
    public string RoomName { get; set; } = string.Empty;

    // Both start and end times are required.
    [Required(ErrorMessage = "Starttidspunkt er påkrevd.")]
    public DateTime? StartTime { get; set; }

    [Required(ErrorMessage = "Sluttidspunkt er påkrevd.")]
    public DateTime? EndTime { get; set; }

    // Number of participants in the booking.
    [Required(ErrorMessage = "Number of participants must be specified")]
    public int NumberOfParticipants { get; set; }

    // Optional course name with a maximum of 30 characters.
    [StringLength(30, ErrorMessage = "Kursnavn kan ikke være lengre enn 30 tegn.")]
    public string? Course { get; set; }

    // Required description with a maximum of 200 characters.
    [Required(ErrorMessage = "Skriv inn en beskrivelse")]
    [StringLength(200, ErrorMessage = "Beskrivelsen kan ikke være lengre enn 200 tegn.")]
    public string Description { get; set; } = string.Empty;
}
