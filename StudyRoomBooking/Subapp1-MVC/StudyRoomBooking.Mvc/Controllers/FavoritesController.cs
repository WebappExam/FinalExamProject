using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyRoomBooking.Mvc.DAL;
using StudyRoomBooking.Mvc.viewModel;

namespace StudyRoomBooking.Mvc.Controllers;

[Authorize]
public class FavoritesController : Controller
{
    private readonly IFavoriteRoomRepository _favoriteRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(
        IFavoriteRoomRepository favoriteRepository,
        IRoomRepository roomRepository,
        ILogger<FavoritesController> logger)
    {
        _favoriteRepository = favoriteRepository;
        _roomRepository = roomRepository;
        _logger = logger;
    }

    // GET: Favorites
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var rooms = await _favoriteRepository
                .GetFavoriteRoomsAsync(userId);

            var viewModels = rooms
                .Select(room => new FavoriteRoomViewModel
                {
                    RoomId = room.RoomId,
                    LocationId = room.LocationId,
                    RoomName = room.RoomName,
                    Building = room.Building,
                    Capacity = room.Capacity,
                    RoomType = room.RoomType
                })
                .ToList();

            return View(viewModels);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve favorite rooms for user {UserId}.",
                userId);

            Response.StatusCode = 500;

            ViewData["FavoritesError"] =
                "Kunne ikke hente favorittrommene. Prøv igjen senere.";

            return View(new List<FavoriteRoomViewModel>());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        int roomId,
        string? returnUrl)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        if (roomId <= 0)
        {
            return BadRequest();
        }

        try
        {
            var room = await _roomRepository.GetRoomById(roomId);

            if (room == null)
            {
                return NotFound();
            }

            await _favoriteRepository.AddAsync(userId, roomId);

            _logger.LogInformation(
                "Room {RoomId} marked as favorite by user {UserId}.",
                roomId,
                userId);

            TempData["SuccessMessage"] = "Rommet er lagt til i favoritter.";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to add favorite room {RoomId} for user {UserId}.",
                roomId,
                userId);

            TempData["ErrorMessage"] =
                "Kunne ikke legge til favoritten. Prøv igjen.";
        }

        return ReturnToPage(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(
        int roomId,
        string? returnUrl)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        if (roomId <= 0)
        {
            return BadRequest();
        }

        try
        {
            await _favoriteRepository.RemoveAsync(userId, roomId);

            _logger.LogInformation(
                "Favorite room {RoomId} removed for user {UserId}.",
                roomId,
                userId);

            TempData["SuccessMessage"] = "Rommet er fjernet fra favoritter.";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to remove favorite room {RoomId} for user {UserId}.",
                roomId,
                userId);

            TempData["ErrorMessage"] =
                "Kunne ikke fjerne favoritten. Prøv igjen.";
        }

        return ReturnToPage(returnUrl);
    }

    // Return to a local page within this application
    private IActionResult ReturnToPage(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "RoomLocation");
    }
}