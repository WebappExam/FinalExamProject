import * as LocationService from './locations/LocationService';
import { apiRequest } from './services/api';

// Fetches a location and its associated rooms.
export async function fetchLocationRooms(locationId) {
    return apiRequest(`/api/locations/${locationId}/rooms`);
}

// Creates a new room through the API.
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
// Fetches a specific room from the API for editing.
export async function fetchRoomById(roomId) {
    return apiRequest(`/api/rooms/${roomId}`);
}

// Saves changes to an existing room through the API.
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
// Deletes a room when permitted by the server.
export async function deleteRoom(roomId) {
    return apiRequest(`/api/rooms/${roomId}`, {
        method: 'DELETE'
    });
}
//Fetches rooms from all locations.
export async function fetchRooms() {
  const locations = await LocationService.fetchLocations();

  //Handles multiple requests because rooms are fetched per location
  const locationsWithRooms = await Promise.all(
    //Combines rooms from different locations into one list
    locations.map(location =>
      fetchLocationRooms(location.locationId)
    )
  );

  return locationsWithRooms.flatMap(location => location.rooms);
}