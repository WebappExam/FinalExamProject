import * as LocationService from './locations/LocationService';
import { apiRequest } from './services/api';

// Henter en lokasjon med rommene som tilhører den.
export async function fetchLocationRooms(locationId) {
    return apiRequest(`/api/locations/${locationId}/rooms`);
}

// Oppretter et nytt rom i databasen gjennom API-et.
export async function createRoom(room) {
    return apiRequest('/api/rooms', {
        method: 'POST',
        body: JSON.stringify({
            roomName: room.RoomName,
            capacity: room.Capacity,
            building: room.Building,
            roomType: room.RoomType,
            locationId: room.LocationId
        })
    });
}
// Henter ett bestemt rom fra API-et for redigering.
export async function fetchRoomById(roomId) {
    return apiRequest(`/api/rooms/${roomId}`);
}

// Lagrer endringer i et eksisterende rom gjennom API-et.
export async function updateRoom(room) {
    return apiRequest(`/api/rooms/${room.RoomId}`, {
        method: 'PUT',
        body: JSON.stringify({
            roomName: room.RoomName,
            capacity: room.Capacity,
            building: room.Building,
            roomType: room.RoomType,
            locationId: room.LocationId,
            available: room.Available
        })
    });
}
// Sletter et rom dersom serveren tillater det.
export async function deleteRoom(roomId) {
    return apiRequest(`/api/rooms/${roomId}`, {
        method: 'DELETE'
    });
}
//Henter alle rom fra alle lokasjoner.
export async function fetchRooms() {
  const locations = await LocationService.fetchLocations();

  //Håndtere flere forespørsler da rom hentes per lokasjon
  const locationsWithRooms = await Promise.all(
    //Samler rom fra ulike lokasjoner i en felles liste
    locations.map(location =>
      fetchLocationRooms(location.locationId)
    )
  );

  return locationsWithRooms.flatMap(location => location.rooms);
}