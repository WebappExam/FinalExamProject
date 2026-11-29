using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

public class FavoriteRoomRepository : IFavoriteRoomRepository
{
    private readonly ApplicationDbContext _db;

    public FavoriteRoomRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Room>> GetFavoriteRoomsAsync(string userId)
    {
        return await _db.FavoriteRooms
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .Select(favorite => favorite.Room)
            .OrderBy(room => room.Building)
            .ThenBy(room => room.RoomName)
            .ToListAsync();
    }

    public async Task<List<int>> GetFavoriteRoomIdsAsync(string userId)
    {
        return await _db.FavoriteRooms
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .Select(favorite => favorite.RoomId)
            .ToListAsync();
    }

    public async Task AddAsync(string userId, int roomId)
    {
        var alreadyExists = await _db.FavoriteRooms
            .AnyAsync(favorite =>
                favorite.UserId == userId &&
                favorite.RoomId == roomId);

        if (alreadyExists)
        {
            return;
        }

        _db.FavoriteRooms.Add(new FavoriteRoom
        {
            UserId = userId,
            RoomId = roomId
        });

        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(string userId, int roomId)
    {
        var favorite = await _db.FavoriteRooms
            .FirstOrDefaultAsync(favorite =>
                favorite.UserId == userId &&
                favorite.RoomId == roomId);

        if (favorite == null)
        {
            return;
        }

        _db.FavoriteRooms.Remove(favorite);

        await _db.SaveChangesAsync();
    }
}