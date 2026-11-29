
using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.DAL;

public interface ILocationRepository
{
    // Retrieve all locations in alphabetical order.
    Task<List<Location>> GetAllAsync();

    // Retrieve all locations ordered by name.
    Task<Location?> GetByIdAsync(int locationId);

    // Retrieve a location with its associated rooms.
    Task<Location?> GetWithRoomsAsync(int locationId);

    // Create a new location.
    Task CreateAsync(Location location);

    // Update an existing location.
    Task UpdateAsync(Location location);

    // Delete a location only if it exists and contains no rooms.
    Task<bool> DeleteAsync(int locationId);

    // Check for duplicate location names, excluding the current location when editing.
    Task<bool> NameExistsAsync(string name, int? excludeLocationId = null);
}
