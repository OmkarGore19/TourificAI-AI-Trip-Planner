namespace TravelPlanner.Domain.Entities;

public class PlaceActivity
{
    public int Id { get; set; }
    public int ItineraryDayId { get; set; }
    public ItineraryDay ItineraryDay { get; set; }
    public string PlaceName { get; set; }
    public string PlaceDetails { get; set; }
    public string? PlaceImageUrl { get; set; }
    public string? GeoCoordinates { get; set; }
    public string? TicketPricing { get; set; }
    public string? BestTimeToVisit { get; set; }
    public string? TimeToTravel { get; set; }
}
