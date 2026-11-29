import { apiRequest } from '../services/api';

// Henter alle lokasjoner fra API-et.
export async function fetchLocations() {
  return apiRequest('/api/locations');
}

// Oppretter en lokasjon i databasen gjennom API-et.
export async function createLocation(location) {
  return apiRequest('/api/locations', {
    method: 'POST',
    body: JSON.stringify({
      name: location.Name
    })
  });
}

// Henter én lokasjon for redigering.
export async function fetchLocationById(locationId) {
  return apiRequest(`/api/locations/${locationId}`);
}

// Lagrer endringer i en eksisterende lokasjon.
export async function updateLocation(location) {
  return apiRequest(`/api/locations/${location.LocationId}`, {
    method: 'PUT',
    body: JSON.stringify({
      name: location.Name
    })
  });
}

// Sletter en lokasjon dersom serveren tillater det.
export async function deleteLocation(locationId) {
  return apiRequest(`/api/locations/${locationId}`, {
    method: 'DELETE'
  });
}