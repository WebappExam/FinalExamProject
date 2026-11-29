using StudyRoomBooking.Mvc.Models;
namespace StudyRoomBooking.Mvc.DAL;
using Microsoft.EntityFrameworkCore;

public class RoomRepository : IRoomRepository

{
    private readonly ApplicationDbContext _db;

    public RoomRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    //Retrieves a room by ID or returns null if it does not exist
    public async Task<Room?> GetRoomById(int roomId)

    {
        return await _db.Rooms.FindAsync(roomId);
    }

    //Metoden som skal lagre et nytt rom 
    public async Task Create(Room room)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
    }
    //Saves changes to an existing room
    public async Task Update(Room room)
    {
        _db.Rooms.Update(room);
        await _db.SaveChangesAsync();
    }

//Deletes a room only if it has no bookings
public async Task<bool> Delete(int roomId)
    {
        var room = await _db.Rooms
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room == null || room.Bookings.Any())
        {
            // The room exists but has bookings, so deletion is not allowed
            return false;
        }
        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();


        return true;

    }





}