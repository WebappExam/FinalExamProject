using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.viewModel;

public class LocationViewModel
{
    public int LocationId { get; set; }

    public string LocationName { get; set; } = string.Empty;

    // Search text displayed in the search field.
    public string? SearchQuery { get; set; }

    // Building selected for filtering rooms.
    public string? Building { get; set; }

    // Minimum required room capacity.
    public int? MinCapacity { get; set; }

    // Selected time interval for searching room availability.
    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    // Restricts search results to available rooms.
    public bool OnlyAvailable { get; set; }

    // IDs of rooms with overlapping bookings during the selected time interval.
    public HashSet<int> OccupiedRoomIds { get; set; } = new();

    // IDs of the current user's favorite rooms.
    public HashSet<int> FavoriteRoomIds { get; set; } = new();
    public List<Room> Rooms { get; set; } = new();
}