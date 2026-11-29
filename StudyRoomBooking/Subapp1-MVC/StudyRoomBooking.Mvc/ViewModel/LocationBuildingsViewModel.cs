namespace StudyRoomBooking.Mvc.viewModel;

// Provides location information and buildings for the building selection page.
public class LocationBuildingsViewModel
{
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;

    public List<string> Buildings { get; set; } = new();
}