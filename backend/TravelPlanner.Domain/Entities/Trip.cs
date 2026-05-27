namespace TravelPlanner.Domain.Entities;

public class Trip
{
    public int Id { get; set; }
    public string ExternalId { get; set; } // URL slug
    public int UserId { get; set; }
    public User User { get; set; }
    public string LocationLabel { get; set; }
    public int NoOfDays { get; set; }
    public string Budget { get; set; }
    public string Traveler { get; set; }
    public string TripDataJson { get; set; } // raw Gemini JSON
    public DateTime CreatedAt { get; set; }

    public ICollection<Hotel> Hotels { get; set; }
    public ICollection<ItineraryDay> Itinerary { get; set; }
}
