import { useState } from 'react';
import { Form, Button } from 'react-bootstrap';
import RoomTable from './RoomTable';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import * as LocationService from '../locations/LocationService';
import * as RoomService from '../RoomService';
import * as BookingService from '../bookings/BookingService';


//Displays the shared room list
const RoomListPage = () => {

  // Stores the location selected by the user.
  const [locationId, setLocationId] = useState('');

  // Fetches locations for the dropdown menu.
  const {
    data: locations = [],
    isLoading: locationsLoading,
    error: locationsError
  } = useQuery({
    queryKey: ['locations'],
    queryFn: LocationService.fetchLocations
  });

  // Fetches rooms belonging to the selected location.
  const {
    data: locationWithRooms,
    isLoading: roomsLoading,
    error: roomsError
  } = useQuery({

    queryKey: ['rooms', locationId],
    queryFn: () => RoomService.fetchLocationRooms(locationId),
    enabled: !!locationId
  });

  // Gets the room list for the selected location.
  const apiRooms = locationWithRooms?.rooms ?? [];

  // Fetches bookings to check room availability.
  const {
    data: bookings = [],
    isLoading: bookingsLoading,
    error: bookingsError
  } = useQuery({
    queryKey: ['bookings'],
    queryFn: BookingService.fetchBookings
  });

  // Stores the search query as the user types.
  const [searchQuery, setSearchQuery] = useState('');
  // Stores an error message if room deletion fails.
  const [deleteError, setDeleteError] = useState('');

  const queryClient = useQueryClient();

  // Refreshes the room list after successful deletion.
  const deleteMutation = useMutation({
    mutationFn: RoomService.deleteRoom,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] });
    }
  });

  // Stores the minimum required capacity, initially set to one
  const [minCapacity, setMinCapacity] = useState('1');
  // Stores the building name used for filtering.
  const [building, setBuilding] = useState('');

  // Stores the selected time range and availability filter.
  const [startTime, setStartTime] = useState('');
  const [endTime, setEndTime] = useState('');
  const [onlyAvailable, setOnlyAvailable] = useState(false);

  // Capacity must be an integer between 1 and 1000.
  const isCapacityValid =
    minCapacity !== '' &&
    Number.isInteger(Number(minCapacity)) &&
    Number(minCapacity) >= 1 &&
    Number(minCapacity) <= 1000;

  // Stores the submitted filters used to update search results.
  const [appliedFilters, setAppliedFilters] = useState({
    searchQuery: '',
    building: '',
    minCapacity: '1',
    startTime: '',
    endTime: '',
    onlyAvailable: false
  });

  //Validates the time range before displaying search results.
  let timeError = '';
  if (onlyAvailable && (!startTime || !endTime)) {
    timeError = 'Velg både start- og sluttidspunkt for å søke etter ledige rom.';
  } else if ((startTime && !endTime) || (!startTime && endTime)) {
    timeError = 'Fyll ut både start- og sluttidspunkt.';
  } else if (
    startTime &&
    endTime &&
    new Date(startTime) >= new Date(endTime)
  ) {
    timeError = 'Sluttidspunkt må være etter starttidspunkt.';
  }

  // Filters rooms by name, building, capacity and availability.
  const filteredRooms = apiRooms.filter(room => {
    const matchesFilters =
      room.roomName.toLowerCase().includes(
        appliedFilters.searchQuery.trim().toLowerCase()
      ) &&
      room.building.toLowerCase().includes(
        appliedFilters.building.trim().toLowerCase()
      ) &&
      room.capacity >= Number(appliedFilters.minCapacity);

    // Regular searches also include rooms with bookings.
    if (!appliedFilters.onlyAvailable) {
      return matchesFilters;
    }

    // Checks whether a room is booked during the selected period.
    const hasOverlap = bookings.some(booking =>
      Number(booking.roomId) === Number(room.roomId) &&
      new Date(appliedFilters.startTime) < new Date(booking.endTime) &&
      new Date(appliedFilters.endTime) > new Date(booking.startTime)
    );
    return matchesFilters && !hasOverlap;
  });

  // Validates and applies filters when the user submits the search.
  const handleSearch = (event) => {
    event.preventDefault();

    if (!isCapacityValid || timeError) {
      return;
    }

    setAppliedFilters({
      searchQuery,
      building,
      minCapacity,
      startTime,
      endTime,
      onlyAvailable
    });
  };

  // Resets search fields to their initial values.
  const resetFilters = () => {
    setSearchQuery('');
    setBuilding('');
    setMinCapacity('1');

    setStartTime('');
    setEndTime('');
    setOnlyAvailable(false);

    // Also resets the search results.
    setAppliedFilters({
      searchQuery: '',
      building: '',
      minCapacity: '1'
    });
  };

  // Requests confirmation and displays deletion errors.
  const handleRoomDeleted = async (roomId) => {
    setDeleteError('');

    const room = apiRooms.find(item => item.roomId === roomId);

    if (!room) {
      return;
    }

    const confirmDelete = window.confirm(
      `Er du sikker på at du vil slette rommet «${room.roomName}»?`
    );

    if (!confirmDelete) {
      return;
    }

    try {
      await deleteMutation.mutateAsync(roomId);
    } catch (error) {
      setDeleteError(
        error instanceof Error
          ? error.message
          : 'Rommet kunne ikke slettes. Prøv igjen.'
      );
    }
  };

  return (

    <div className="text-start room-page">
      <h1 className="room-page-title">Finn et grupperom</h1>
      <p className="text-muted">
        Søk etter romnavn, bygg og kapasitet, eller finn ledige rom i ønsket tidsrom.
      </p>

      {/*---------------------Hide room creation and location management from regular users --------------------------*/}
      {/* Opens the creation page without reloading the application. *
      <Link to="/roomcreate" className="btn btn-primary mb-3">
        Opprett nytt rom
      </Link>

      <Link to="/locations" className="btn btn-secondary mb-3 ms-2">
        Administrer lokasjoner
      </Link>
      */}

      {/* Uses custom validation messages on form submission. */}
      <Form className="room-search-panel" onSubmit={handleSearch} noValidate>
        <div className="room-search-fields">

          <Form.Group className="mb-3" controlId="locationSearch">
            <Form.Label>Lokasjon</Form.Label>
            <Form.Select
              value={locationId}
              onChange={e => setLocationId(e.target.value)}
              disabled={locationsLoading || !!locationsError}
            >
              <option value="">
                {locationsLoading ? 'Laster lokasjoner …' : 'Velg lokasjon'}
              </option>

              {locations.map(location => (
                <option
                  key={location.locationId}
                  value={location.locationId}
                >
                  {location.name}
                </option>
              ))}
            </Form.Select>

            {locationsError && (
              <p className="text-danger" role="alert">
                Kunne ikke hente lokasjonene.
              </p>
            )}
          </Form.Group>

          <Form.Group className="mb-3" controlId="roomSearch">
            <Form.Label>Søk etter rom</Form.Label>
            <Form.Control
              type="text"
              placeholder="Skriv inn romnavn"
              value={searchQuery}
              onChange={e => setSearchQuery(e.target.value)}
            />
          </Form.Group>

          {/* Filters by building; an empty field includes all buildings.*/}
          <Form.Group className="mb-3" controlId="buildingSearch">
            <Form.Label>Bygg</Form.Label>
            <Form.Control
              type="text"
              placeholder="Skriv bygg, for eksempel P35"
              value={building}
              onChange={e => setBuilding(e.target.value)}
            />
          </Form.Group>

          {/* Filters by the minimum required room capacity. */}
          <Form.Group className="mb-3" controlId="minCapacity">
            <Form.Label>Minste kapasitet (antall personer)</Form.Label>
            <Form.Control
              type="number"
              min="1"
              max="1000"
              step="1" required
              placeholder="Skriv inn antall personer"
              value={minCapacity}
              onChange={e => setMinCapacity(e.target.value)}
            />
          </Form.Group>

          {/* Selects the start of the time range. */}
          <Form.Group className="mb-3" controlId="startTime">
            <Form.Label>Fra dato og klokkeslett</Form.Label>
            <Form.Control
              type="datetime-local"
              value={startTime}
              onChange={e => setStartTime(e.target.value)}
            />
          </Form.Group>

          {/* Selects the end of the time range. */}
          <Form.Group className="mb-3" controlId="endTime">
            <Form.Label>Til dato og klokkeslett</Form.Label>
            <Form.Control
              type="datetime-local"
              value={endTime}
              onChange={e => setEndTime(e.target.value)}
            />
          </Form.Group>

        </div>

        {/* Stores whether the search should show available rooms only. */}
        <Form.Check
          type="checkbox"
          id="onlyAvailable"
          label="Vis kun ledige rom"
          className="mb-3"
          checked={onlyAvailable}
          onChange={e => setOnlyAvailable(e.target.checked)}
        />

        {timeError && (
          <p className="text-danger fw-bold">
            {timeError}
          </p>
        )}

        <p className="text-muted room-search-help">
          Velg en tidsperiode og kryss av «Vis kun ledige rom» for å søke etter ledige rom.
        </p>

        <div className="room-search-actions">
          <Button
            type="submit"
            variant="primary"
            className="room-search-button"
          >
            Søk
          </Button>

          <Button
            type="button"
            variant="outline-dark"
            onClick={resetFilters}
          >
            Nullstill filtre
          </Button>
        </div>

      </Form>
      {/* Displays an error when a room cannot be deleted. */}
      {deleteError && (
        <p className="text-danger fw-bold" role="alert">
          {deleteError}
        </p>
      )}

      {/* Displays an error for missing or invalid capacity. */}
      {!isCapacityValid && (
        <p className="text-danger fw-bold">
          Skriv inn et helt tall mellom 1 og 1000.
        </p>
      )}

      {/* Shows a loading message while fetching rooms. */}
      {roomsLoading && (
        <p>Laster rom …</p>
      )}

      {/* Displays an error if rooms cannot be fetched. */}
      {roomsError && (
        <p className="text-danger" role="alert">
          Kunne ikke hente rommene.
        </p>
      )}

      {/* Shows a loading message while fetching bookings. */}
      {appliedFilters.onlyAvailable && bookingsLoading && (
        <p>Kontrollerer ledige rom …</p>
      )}

      {/* Displays an error if availability cannot be checked. */}
      {appliedFilters.onlyAvailable && bookingsError && (
        <p className="text-danger" role="alert">
          Kunne ikke kontrollere hvilke rom som er ledige.
        </p>
      )}


      {/*Conditional rendering: shows results when capacity and time inputs are valid*/}
      {locationId && !roomsLoading && !roomsError && isCapacityValid && !timeError &&
      (!appliedFilters.onlyAvailable || (!bookingsLoading && !bookingsError)) && (
        <>
          {/*Conditional rendering: displays either no results or the room table*/}
          {filteredRooms.length === 0 ? (
            <p>Søket ditt gir ingen treff</p>
          ) : (
            <RoomTable
              rooms={filteredRooms}
              onRoomDeleted={handleRoomDeleted}
            />
          )}
        </>
      )}
    </div>
  );

};
export default RoomListPage;
