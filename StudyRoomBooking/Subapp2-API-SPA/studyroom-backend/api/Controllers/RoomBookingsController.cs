using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyRoomBooking.Mvc.DAL;
using StudyRoomBooking.Mvc.DTOs;
using StudyRoomBooking.Mvc.Models;
using System.Security.Claims;
namespace StudyRoomBooking.Mvc.Controllers;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/bookings")]
public class RoomBookingsController(
    IRoomBookingRepository bookingRepository,
    IRoomRepository roomRepository,
    ApplicationDbContext db,
    ILogger<RoomBookingsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoomBookingDto>>> GetBookings()
    {
        var organizerId = GetCurrentUserId();
        if (organizerId is null)
        {
            return Unauthorized();
        }

        var bookings = await bookingRepository.GetByOrganizerIdAsync(organizerId);
        return Ok(bookings.Select(ToDto).ToList());
    }

    [HttpGet("{bookingId:int}")]
    public async Task<ActionResult<RoomBookingDto>> GetBooking(int bookingId)
    {
        var booking = await bookingRepository.GetByIdAsync(bookingId);
        if (booking is null || booking.OrganizerId != GetCurrentUserId())
        {
            logger.LogWarning(
                "Booking {BookingId} was not found for the current user",
                bookingId);
            return Problem(
                title: "Booking not found",
                detail: $"Booking with ID {bookingId} does not exist.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(ToDto(booking));
    }

    [HttpPost]
    public async Task<ActionResult<RoomBookingDto>> CreateBooking(
        CreateBookingRequest request)
    {
        var organizerId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(organizerId) ||
            !await db.Users.AnyAsync(user => user.Id == organizerId))
        {
            logger.LogWarning("Booking creation rejected because the authenticated organizer is invalid");
            return Unauthorized();
        }

        var room = await roomRepository.GetRoomById(request.RoomId);
        if (room is null)
        {
            logger.LogWarning("Booking creation rejected because room {RoomId} was not found", request.RoomId);
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    [nameof(request.RoomId)] =
                        ["The specified room does not exist."]
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred."
            });
        }

        if (await bookingRepository.HasOverlappingBookingsAsync(
                request.RoomId,
                request.StartTime!.Value,
                request.EndTime!.Value))
        {
            logger.LogWarning(
                "Booking creation rejected because room {RoomId} is already booked between {StartTime} and {EndTime}",
                request.RoomId,
                request.StartTime,
                request.EndTime);
            return Problem(
                title: "Booking conflict",
                detail: "The room is already booked during this time.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var booking = new RoomBooking
        {
            StartTime = request.StartTime.Value,
            EndTime = request.EndTime.Value,
            Course = request.Course,
            Description = request.Description ?? string.Empty,
            RoomId = request.RoomId,
            OrganizerId = organizerId
        };

        await bookingRepository.Create(booking);

        return CreatedAtAction(
            nameof(GetBooking),
            new { bookingId = booking.Id },
            ToDto(booking));
    }

    [HttpPut("{bookingId:int}")]
    public async Task<IActionResult> UpdateBooking(
        int bookingId,
        CreateBookingRequest request)
    {
        var booking = await bookingRepository.GetByIdAsync(bookingId);
        if (booking is null || booking.OrganizerId != GetCurrentUserId())
        {
            logger.LogWarning(
                "Booking update rejected because booking {BookingId} was not found for the current user",
                bookingId);
            return Problem(
                title: "Booking not found",
                detail: $"Booking with ID {bookingId} does not exist.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var room = await roomRepository.GetRoomById(request.RoomId);
        if (room is null)
        {
            logger.LogWarning("Booking update rejected because room {RoomId} was not found", request.RoomId);
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    [nameof(request.RoomId)] =
                        ["The specified room does not exist."]
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred."
            });
        }

        if (await bookingRepository.HasOverlappingBookingsAsync(
                request.RoomId,
                request.StartTime!.Value,
                request.EndTime!.Value,
                bookingId))
        {
            logger.LogWarning(
                "Booking update rejected because room {RoomId} is already booked between {StartTime} and {EndTime}",
                request.RoomId,
                request.StartTime,
                request.EndTime);
            return Problem(
                title: "Booking conflict",
                detail: "The room is already booked during this time.",
                statusCode: StatusCodes.Status409Conflict);
        }

        booking.StartTime = request.StartTime.Value;
        booking.EndTime = request.EndTime.Value;
        booking.Course = request.Course;
        booking.Description = request.Description ?? string.Empty;
        booking.RoomId = request.RoomId;

        await bookingRepository.UpdateAsync(booking);

        return NoContent();
    }

    [HttpDelete("{bookingId:int}")]
    public async Task<IActionResult> DeleteBooking(int bookingId)
    {
        var booking = await bookingRepository.GetByIdAsync(bookingId);
        if (booking is null || booking.OrganizerId != GetCurrentUserId())
        {
            logger.LogWarning(
                "Booking deletion rejected because booking {BookingId} was not found for the current user",
                bookingId);
            return Problem(
                title: "Booking not found",
                detail: $"Booking with ID {bookingId} does not exist.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var deleted = await bookingRepository.DeleteAsync(bookingId);
        if (!deleted)
        {
            logger.LogWarning("Booking deletion rejected because booking {BookingId} was not found", bookingId);
            return Problem(
                title: "Booking not found",
                detail: $"Booking with ID {bookingId} does not exist.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return NoContent();
    }

    private static RoomBookingDto ToDto(RoomBooking booking) => new()
    {
        Id = booking.Id,
        StartTime = booking.StartTime,
        EndTime = booking.EndTime,
        Course = booking.Course,
        Description = booking.Description,
        RoomId = booking.RoomId
    };

    private string? GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);
}
