import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import RoomForm from './RoomForm';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as LocationService from '../locations/LocationService';
import * as RoomService from '../RoomService';

// Receives locations and save handling from the parent component.
// Room creation is handled through the API.
const RoomCreatePage = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();


  // Fetches locations through the API.
  const { data: locations = [], isLoading, error } = useQuery({
    queryKey: ['locations'],
    queryFn: LocationService.fetchLocations
  });

  // Creates a room through the API and refreshes the room list.
  const createMutation = useMutation({
    mutationFn: RoomService.createRoom,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] });
    }
  });
  const [submitting, setSubmitting] = useState(false);

  // Saves the room and navigates to the room overview.
  const handleCreate = async (room) => {
    setSubmitting(true);

    try {
      await createMutation.mutateAsync(room);
      navigate('/rooms');
    } finally {
      setSubmitting(false);
    }
  };

  if (isLoading) return <p>Laster lokasjoner …</p>;

  if (error) return <p className="text-danger">Kunne ikke hente lokasjonene.</p>;

  return (
    <div className="text-start">
      <h1>Opprett nytt rom</h1>

      <RoomForm
        locations={locations.map(location => ({
          LocationId: location.locationId,
          Name: location.name
        }))}
        onRoomChanged={handleCreate}
        onCancel={() => navigate('/rooms')}
        submitting={submitting}
      />
    </div>
  );
};

export default RoomCreatePage;