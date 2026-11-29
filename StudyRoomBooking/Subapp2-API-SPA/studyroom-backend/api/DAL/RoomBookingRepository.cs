using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.Models;
namespace StudyRoomBooking.Mvc.DAL;

public class RoomBookingRepository : IRoomBookingRepository
{
    private readonly ApplicationDbContext _db;

    public RoomBookingRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    //Saves a new booking
    public async Task Create(RoomBooking booking)
    {
        _db.RoomBooking.Add(booking);
        await _db.SaveChangesAsync();
    }

    //Retrieves a booking by its ID
    public async Task<RoomBooking?> GetRoomBookingAsync (int bookingId)
    {
        return await _db.RoomBooking.FindAsync(bookingId);
    }

    //Deletes a booking from the database
    public async Task DeleteAsync(RoomBooking booking)
    {
        _db.RoomBooking.Remove(booking);
        await _db.SaveChangesAsync();
    
    }

    //Retrieves a user's bookings with room details
    public async Task<IEnumerable<RoomBooking>> GetByOrganizerIdAsync(
        string organizerId)
    { 
        return await _db.RoomBooking
    .AsNoTracking()
    .Where(booking => booking.OrganizerId == organizerId)
    .Include(booking => booking.Room)
    .OrderBy(booking => booking.StartTime)
    .ToListAsync ();

}
    // Retrieve all bookings
    public async Task<List<RoomBooking>> GetAllAsync()
    {
        return await _db.RoomBooking
            .AsNoTracking()
            .OrderBy(b => b.StartTime)
            .ToListAsync();
    }

    // Retrieve one booking
    public async Task<RoomBooking?> GetByIdAsync(int id)
    {
        return await _db.RoomBooking
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }


    // Update an existing booking
    public async Task UpdateAsync(RoomBooking booking)
    {
        _db.RoomBooking.Update(booking);
        await _db.SaveChangesAsync();
    }

    // Delete an existing booking
    public async Task<bool> DeleteAsync(int id)
    {
        var booking = await _db.RoomBooking
            .FindAsync(id);

        if (booking == null)
        {
            return false;
        }

        _db.RoomBooking.Remove(booking);
        await _db.SaveChangesAsync();

        return true;
    }

    // Check whether a room is booked during the requested period
    public async Task<bool> HasOverlappingBookingsAsync(
        int roomId,
        DateTime startTime,
        DateTime endTime,
        int? excludeBookingId = null)
    {
        return await _db.RoomBooking.AnyAsync(b =>
            b.RoomId == roomId &&
            b.StartTime < endTime &&
            b.EndTime > startTime &&
            (!excludeBookingId.HasValue ||
             b.Id != excludeBookingId.Value));
    }
}