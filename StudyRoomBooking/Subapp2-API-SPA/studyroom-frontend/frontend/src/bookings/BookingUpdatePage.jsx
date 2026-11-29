
import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import BookingForm from './BookingForm';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as BookingService from './BookingService';
import * as RoomService from '../RoomService';
import { useAuth } from '../auth/authState';

// Uses the shared form to edit a booking.
const BookingUpdatePage = () => {
  const navigate = useNavigate();
  const { bookingId } = useParams();
  const [submitting, setSubmitting] = useState(false);
  const { email } = useAuth();

  const queryClient = useQueryClient();

  // Fetches all rooms through the API.
  const {
    data: rooms = [],
    isLoading: roomsLoading,
    error: roomsError
  } = useQuery({
    queryKey: ['rooms', 'all'],
    queryFn: RoomService.fetchRooms,
    select: data => data.map(room => ({
      RoomId: room.roomId,
      RoomName: room.roomName
    }))
  });

  // Fetches the booking to edit from the API.
  const {
    data: booking,
    isLoading,
    error: fetchError
  } = useQuery({
    queryKey: ['bookings', email, bookingId],
    queryFn: () => BookingService.fetchBookingById(bookingId),
    enabled: !!bookingId,
    select: data => ({
      Id: data.id,
      RoomId: data.roomId,
      StartTime: data.startTime,
      EndTime: data.endTime,
      Course: data.course,
      Description: data.description
    })
  });

  // Updates the booking through the API.
  const updateMutation = useMutation({
    mutationFn: BookingService.updateBooking,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
    }
  });

  if (isLoading || roomsLoading) {
    return <p>Laster bookinginformasjon …</p>;
  }

  if (fetchError || roomsError) {
    return <p className="text-danger">Kunne ikke hente bookinginformasjonen.</p>;
  }

  // Displays a message if the booking does not exist.
  if (!booking) {
    return <p>Bookingen ble ikke funnet.</p>;
  }

  // Updates the booking and returns to the overview.
  const handleUpdate = async (updatedBooking) => {
    setSubmitting(true);

    try {
      await updateMutation.mutateAsync(updatedBooking);
      navigate('/bookings');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="text-start">
      <h1>Rediger booking</h1>

      <BookingForm
        rooms={rooms}
        initialValues={booking}
        bookingId={booking.Id}
        onBookingChanged={handleUpdate}
        onCancel={() => navigate('/bookings')}
        submitting={submitting}
      />
    </div>
  );
};

export default BookingUpdatePage;
