namespace StudyRoomBooking.Mvc.viewModel;

// Provides booking details to the view without exposing the organizer's ID.
public class RoomBookingDetailsViewModel
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public string? Course { get; set; }
    public string Description { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfParticipants { get; set; }
}