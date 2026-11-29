using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.Models;
using StudyRoomBooking.Mvc.DAL.SeedData;

namespace StudyRoomBooking.Mvc.DAL;

// Seed the database with predefined locations and rooms.
public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await AddLocationWithRoomsAsync(db, "Holmlia", HolmliaRooms.GetRooms());
        await AddLocationWithRoomsAsync(db, "Pilestredet", PilestredetRooms.GetRooms());
        await AddLocationWithRoomsAsync(db, "Kjeller", KjellerRooms.GetRooms());
    }

    private static async Task AddLocationWithRoomsAsync(
        ApplicationDbContext db,
        string locationName,
        params Room[] rooms)
    {
        var location = await db.Locations
            .FirstOrDefaultAsync(l => l.Name == locationName);

        // Create the location if it does not already exist.
        if (location == null)
        {
            location = new Location
            {
                Name = locationName
            };

            db.Locations.Add(location);
            await db.SaveChangesAsync();
        }

        // Add only rooms that do not already exist at this location.
        foreach (var room in rooms)
        {
            var roomExists = await db.Rooms.AnyAsync(r =>
                r.LocationId == location.LocationId &&
                r.RoomName == room.RoomName);

            if (!roomExists)
            {
                room.Location = location;
                db.Rooms.Add(room);
            }
        }

        await db.SaveChangesAsync();
    }
}