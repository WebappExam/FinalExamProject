using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

public interface IRoomBookingRepository
{
    // Create a new booking.
    Task Create(RoomBooking booking);

    // Retrieve a booking by its ID.
    Task<RoomBooking?> GetRoomBookingAsync(int bookingId);

    // Delete an existing booking.
    Task DeleteAsync(RoomBooking booking);

    // Retrieve all bookings for a specific organizer.
    Task<IEnumerable<RoomBooking>> GetByOrganizerIdAsync(string organizerId);

    // Retrieve all bookings.
    Task<List<RoomBooking>> GetAllAsync();

    // Retrieve a booking by its ID.
    Task<RoomBooking?> GetByIdAsync(int id);

    // Update an existing booking.
    Task UpdateAsync(RoomBooking booking);

    // Delete a booking by its ID.
    Task<bool> DeleteAsync(int id);

    // Check for overlapping bookings, excluding the current booking when editing.
    Task<bool> HasOverlappingBookingsAsync(
        int roomId,
        DateTime startTime,
        DateTime endTime,
        int? excludeBookingId = null);

    // Retrieve unique IDs of occupied rooms at the selected location and time.
    Task<List<int>> GetOccupiedRoomIdAsync(
        int locationId,
        DateTime startTime,
        DateTime endTime);
}