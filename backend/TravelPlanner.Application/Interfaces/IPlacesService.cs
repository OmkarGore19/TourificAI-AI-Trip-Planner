namespace TravelPlanner.Application.Interfaces;

public interface IPlacesService
{
    Task<string?> GetPlacePhotoUrlAsync(string textQuery);
}
