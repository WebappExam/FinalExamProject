using StudyRoomBooking.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace StudyRoomBooking.Mvc.DAL;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _db;

    public RoomRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    // Retrieve a room by its ID, or return null if it does not exist.
    public async Task<Room?> GetRoomById(int roomId)
    {
        return await _db.Rooms.FindAsync(roomId);
    }

    // Save a new room to the database.
    public async Task Create(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
    }

    // Save changes to an existing room.
    public async Task Update(Room room)
    {
        _db.Rooms.Update(room);
        await _db.SaveChangesAsync();
    }

    // Delete the room only if it exists and has no bookings.
    public async Task<bool> Delete(int roomId)
    {
        var room = await _db.Rooms
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room == null || room.Bookings.Any())
        {
            return false;
        }

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();

        return true;
    }
}