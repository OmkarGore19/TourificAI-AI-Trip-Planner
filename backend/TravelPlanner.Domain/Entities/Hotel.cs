namespace TravelPlanner.Domain.Entities;

public class Hotel
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip Trip { get; set; }
    public string HotelName { get; set; }
    public string Address { get; set; }
    public string Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? GeoCoordinates { get; set; }
    public string? Rating { get; set; }
    public string? Description { get; set; }
}
