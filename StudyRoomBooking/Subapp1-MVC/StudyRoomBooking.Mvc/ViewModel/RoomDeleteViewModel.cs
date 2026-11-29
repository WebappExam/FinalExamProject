namespace StudyRoomBooking.Mvc.viewModel;

public class RoomDeleteViewModel
{
    // Identifies the room to be deleted.
    public int RoomId { get; set; }

    // Identifies the location to return to after deletion.
    public int LocationId { get; set; }

    // Room information displayed on the deletion confirmation page.
    public int? Capacity { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
}