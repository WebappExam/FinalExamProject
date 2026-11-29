namespace StudyRoomBooking.Mvc.viewModel;

public class FavoriteRoomViewModel
{
    public int RoomId { get; set; }

    public int LocationId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public string Building { get; set; } = string.Empty;

    public int? Capacity { get; set; }

    public string RoomType { get; set; } = string.Empty;
}