namespace TravelPlanner.Domain.Entities;

public class ItineraryDay
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip Trip { get; set; }
    public int DayNumber { get; set; }
    
    public ICollection<PlaceActivity> Activities { get; set; }
}
