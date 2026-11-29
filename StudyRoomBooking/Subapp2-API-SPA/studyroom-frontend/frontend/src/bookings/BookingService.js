
import { apiRequest } from '../services/api';

// Henter bookinger med JWT-token.
export async function fetchBookings() {
    return apiRequest('/api/bookings');
}

// Oppretter en booking for den innloggede brukeren.
export async function createBooking(booking) {
    return apiRequest('/api/bookings', {
        method: 'POST',
        body: JSON.stringify({
            roomId: booking.RoomId,
            startTime: booking.StartTime,
            endTime: booking.EndTime,
            course: booking.Course,
            description: booking.Description
        })
    });
}

// Henter én booking med JWT-token.
export async function fetchBookingById(bookingId) {
    return apiRequest(`/api/bookings/${bookingId}`);
}

// Oppdaterer en eksisterende booking med JWT-token.
export async function updateBooking(booking) {
    return apiRequest(`/api/bookings/${booking.Id}`, {
        method: 'PUT',
        body: JSON.stringify({
            roomId: booking.RoomId,
            startTime: booking.StartTime,
            endTime: booking.EndTime,
            course: booking.Course,
            description: booking.Description
        })
    });
}

// Sletter en booking med JWT-token.
export async function deleteBooking(bookingId) {
    return apiRequest(`/api/bookings/${bookingId}`, {
        method: 'DELETE'
    });
}
