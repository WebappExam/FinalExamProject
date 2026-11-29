using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;
public interface IRoomRepository
{
    //Metoden som skal lagre et nytt rom 
    Task Create(Room room);

    //Retrieves a room by ID
    Task<Room?> GetRoomById(int roomId);


    //Saves changes to an existing room
    Task Update(Room room);
    
    //Sletter rom med Id
    Task<bool> Delete(int roomId);
}