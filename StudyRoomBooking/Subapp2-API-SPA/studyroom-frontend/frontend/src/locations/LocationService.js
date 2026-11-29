import { apiRequest } from '../services/api';

// Fetches all locations from the API.
export async function fetchLocations() {
  return apiRequest('/api/locations');
}

// Creates a location through the API.
export async function createLocation(location) {
  return apiRequest('/api/locations', {
    method: 'POST',
    body: JSON.stringify({
      name: location.Name
    })
  });
}

// Fetches a location for editing.
export async function fetchLocationById(locationId) {
  return apiRequest(`/api/locations/${locationId}`);
}

// Saves changes to an existing location.
export async function updateLocation(location) {
  return apiRequest(`/api/locations/${location.LocationId}`, {
    method: 'PUT',
    body: JSON.stringify({
      name: location.Name
    })
  });
}

// Deletes a location when permitted by the server.
export async function deleteLocation(locationId) {
  return apiRequest(`/api/locations/${locationId}`, {
    method: 'DELETE'
  });
}