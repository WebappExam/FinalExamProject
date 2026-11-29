namespace StudyRoomBooking.Mvc.viewModel;

public class RoomBookingListViewModel
{
    // Identifies the booking.
    public int BookingId { get; set; }

    // Information displayed in the booking list.
    public string RoomName { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public string? Course { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfParticipants { get; set; }
}
