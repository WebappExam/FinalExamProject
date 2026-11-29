import { useState } from 'react';
import { Form, Button, Alert } from 'react-bootstrap';

// Shared form for creating and editing bookings.
const BookingForm = ({
    onBookingChanged,
    onCancel,
    rooms = [],
    initialValues = {},
    bookingId,
    submitting = false
}) => {

    const [roomId, setRoomId] = useState(initialValues.RoomId ?? '');
    const [startTime, setStartTime] = useState(initialValues.StartTime ?? '');
    const [endTime, setEndTime] = useState(initialValues.EndTime ?? '');
    const [course, setCourse] = useState(initialValues.Course ?? '');
    const [description, setDescription] = useState(initialValues.Description ?? '');
    const [validationError, setValidationError] = useState('');
    const isEditing = bookingId !== undefined && bookingId !== null;

    // Passes booking information to the parent component.
    const handleSubmit = async (event) => {
        event.preventDefault();

        setValidationError('');

        // Checks that a valid room has been selected.
        if (!rooms.some(room => room.RoomId === Number(roomId))) {
            setValidationError('Du må velge et gyldig rom.');
            return;
        }

        // Checks that start and end times are provided.
        if (!startTime || !endTime) {
            setValidationError('Du må velge starttid og sluttid.');
            return;
        }

        // Converts the selected times into comparable date values.
        const start = new Date(startTime);
        const end = new Date(endTime);

        // Validates the selected date and time values.
        if (Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) {
            setValidationError('Du må oppgi gyldige tidspunkter.');
            return;
        }

        // The start time cannot be in the past.
        if (start < new Date()) {
            setValidationError('Starttidspunktet kan ikke være i fortiden.');
            return;
        }

        // The end time must be after the start time.
        if (end <= start) {
            setValidationError('Sluttidspunktet må være etter starttidspunktet.');
            return;
        }

        // Checks that the description is not empty.
        if (!description.trim()) {
            setValidationError('Du må skrive inn en beskrivelse.');
            return;
        }
        // Kurs er valgfritt, men kan ikke overstige 30 tegn.
        if (course.trim().length > 50) {
            setValidationError('Kursnavn kan ikke være lengre enn 50 tegn.');
            return;
        }

        // Beskrivelsen kan ikke overstige 200 tegn.
        if (description.trim().length > 200) {
            setValidationError('Beskrivelsen kan ikke være lengre enn 200 tegn.');
            return;
        }
        const booking = {
            Id: bookingId,
            RoomId: Number(roomId),
            StartTime: startTime,
            EndTime: endTime,
            Course: course.trim(),
            Description: description.trim()
        };

        try {
            await onBookingChanged(booking);
        } catch (error) {
            setValidationError(error.message);
        }
    };

    return (
        <Form className="booking-form" noValidate onSubmit={handleSubmit}>
            <Form.Group className="mb-3" controlId="bookingRoom">
                <Form.Label>Rom</Form.Label>
                <Form.Select
                    value={roomId}
                    onChange={e => setRoomId(e.target.value)}
                    required
                >
                    <option value="">Velg rom</option>
                    {rooms.map(room => (
                        <option key={room.RoomId} value={room.RoomId}>
                            {room.RoomName}
                        </option>
                    ))}
                </Form.Select>
            </Form.Group>

            <Form.Group className="mb-3" controlId="bookingStart">
                <Form.Label>Starttid</Form.Label>
                <Form.Control
                    type="datetime-local"
                    value={startTime}
                    onChange={e => setStartTime(e.target.value)}
                    required
                />
            </Form.Group>

            <Form.Group className="mb-3" controlId="bookingEnd">
                <Form.Label>Sluttid</Form.Label>
                <Form.Control
                    type="datetime-local"
                    value={endTime}
                    onChange={e => setEndTime(e.target.value)}
                    required
                />
            </Form.Group>

            <Form.Group className="mb-3" controlId="bookingCourse">
                <Form.Label>Kurs (valgfritt)</Form.Label>
                <Form.Control
                    type="text"
                    value={course}
                    onChange={e => setCourse(e.target.value)}
                    maxLength={50}
                />
            </Form.Group>

            <Form.Group className="mb-3" controlId="bookingDescription">
                <Form.Label>Beskrivelse</Form.Label>
                <Form.Control
                    as="textarea"
                    rows={3}
                    value={description}
                    onChange={e => setDescription(e.target.value)}
                    required
                />
            </Form.Group>


            {/* Displays an error when the form data is invalid. */}
            {validationError && (
                <Alert variant="danger" className="fw-bold">
                    {validationError}
                </Alert>
            )}

            <div className="booking-form-actions">
                 {/* Disables the button while saving to prevent duplicate submissions. */}
                <Button
                    type="submit"
                    variant="primary"
                    className="room-search-button"
                    disabled={submitting}
                >
                    {submitting
                        ? 'Lagrer …'
                        : isEditing
                            ? 'Lagre endringer'
                            : 'Opprett booking'}
                </Button>

                <Button
                    type="button"
                    variant="outline-dark"
                    onClick={onCancel}
                    disabled={submitting}
                >
                    Avbryt
                </Button>
            </div>
        </Form>
    );
};

export default BookingForm;
