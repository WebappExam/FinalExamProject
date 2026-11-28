using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

public interface IFavoriteRoomRepository
{
    Task<List<Room>> GetFavoriteRoomsAsync(string userId);

    Task<List<int>> GetFavoriteRoomIdsAsync(string userId);

    Task AddAsync(string userId, int roomId);

    Task RemoveAsync(string userId, int roomId);
}