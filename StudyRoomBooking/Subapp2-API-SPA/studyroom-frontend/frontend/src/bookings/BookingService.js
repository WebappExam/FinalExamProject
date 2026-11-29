
import { apiRequest } from '../services/api';

// Fetches bookings using JWT authentication.
export async function fetchBookings() {
    return apiRequest('/api/bookings');
}

// Creates a booking for the authenticated user.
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

// Fetches a booking using JWT authentication.
export async function fetchBookingById(bookingId) {
    return apiRequest(`/api/bookings/${bookingId}`);
}

// Updates an existing booking using JWT authentication.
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

// Deletes a booking using JWT authentication.
export async function deleteBooking(bookingId) {
    return apiRequest(`/api/bookings/${bookingId}`, {
        method: 'DELETE'
    });
}
