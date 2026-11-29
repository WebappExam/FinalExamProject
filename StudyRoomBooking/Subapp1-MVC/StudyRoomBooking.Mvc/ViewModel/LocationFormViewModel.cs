using System.ComponentModel.DataAnnotations;

namespace StudyRoomBooking.Mvc.viewModel;

public class LocationFormViewModel
{
    // Identifies the location.
    public int LocationId { get; set; }

    // Requires a location name between 2 and 50 characters.
    [Required(ErrorMessage = "Lokasjonsnavn er påkrevd.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Navnet må være mellom 2 og 50 tegn.")]
    public string Name { get; set; } = string.Empty;
}
