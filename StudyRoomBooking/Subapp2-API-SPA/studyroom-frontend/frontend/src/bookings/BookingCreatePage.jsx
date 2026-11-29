import { useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import BookingForm from './BookingForm';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as BookingService from './BookingService';
import * as RoomService from '../RoomService';


// Uses the shared form to create a booking.
const BookingCreatePage = () => {
  const navigate = useNavigate();

  const queryClient = useQueryClient();

  // Fetches all rooms through the API.
  const { data: rooms = [], isLoading, error } = useQuery({
    queryKey: ['rooms', 'all'],
    queryFn: RoomService.fetchRooms,
    select: data => data.map(room => ({
      RoomId: room.roomId,
      RoomName: room.roomName
    }))
  });

  // Creates a booking through the API and refreshes the booking list.
  const createMutation = useMutation({
    mutationFn: BookingService.createBooking,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] });
    }
  });

  // Reads the selected room from the URL and checks that it exists.
  const [searchParams] = useSearchParams();
  const selectedRoom = rooms.find( //Finds the selected room first
    room => Number(room.RoomId) === Number(searchParams.get('roomId'))
  );
  const [submitting, setSubmitting] = useState(false); //Tracks the current save operation

  // Saves the booking and returns to the overview.
  const handleCreate = async (booking) => {
    setSubmitting(true); //Det lagres

    try {
      await createMutation.mutateAsync(booking); //Sends the request to the API
      navigate('/bookings');
    } finally { //Runs after the request regardless of success or failure
      setSubmitting(false); //Resets the state
    }
  };

  if (isLoading) return <p>Laster rom …</p>;

  if (error) return <p className="text-danger">Kunne ikke hente rommene.</p>;

  return (
    <div className="text-start">
      <h1>Opprett ny booking</h1>

{/* Forhåndsvelger rom hvis ID finnes, ellers brukes tom verdi.
    Lagringstilstanden sendes til BookingForm via props. */}
      <BookingForm
        rooms={rooms}
        initialValues={{ RoomId: selectedRoom?.RoomId ?? '' }}
        onBookingChanged={handleCreate}
        onCancel={() => navigate('/bookings')}
        submitting={submitting}
      />
    </div>
  );
};

export default BookingCreatePage;
