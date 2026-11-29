using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

public interface IRoomRepository
{
    // Save a new room to the database.
    Task Create(Room room);

    // Retrieve a room by its ID.
    Task<Room?> GetRoomById(int roomId);

    // Save changes to an existing room.
    Task Update(Room room);

    // Delete a room by its ID.
    Task<bool> Delete(int roomId);
}