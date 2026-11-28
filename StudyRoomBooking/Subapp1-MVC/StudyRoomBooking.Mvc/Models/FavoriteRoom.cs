namespace StudyRoomBooking.Mvc.Models;

// Connects a user to a favorite room
public class FavoriteRoom
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
}