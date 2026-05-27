using Newtonsoft.Json.Linq;
using TravelPlanner.Application.DTOs;
using TravelPlanner.Application.Interfaces;
using TravelPlanner.Domain.Entities;

namespace TravelPlanner.Infrastructure.Services;

public class TripService : ITripService
{
    private readonly IGeminiService _geminiService;
    private readonly ITripRepository _tripRepository;

    public TripService(IGeminiService geminiService, ITripRepository tripRepository)
    {
        _geminiService = geminiService;
        _tripRepository = tripRepository;
    }

    public async Task<Trip> GenerateAndSaveTripAsync(CreateTripRequest request, int userId)
    {
        // 1. Call Gemini to get JSON
        var jsonResult = await _geminiService.GenerateTripPlanAsync(request);

        // 2. Parse JSON
        var parsedJson = JObject.Parse(jsonResult);
        
        var trip = new Trip
        {
            ExternalId = Guid.NewGuid().ToString("N"),
            UserId = userId,
            LocationLabel = request.Location,
            NoOfDays = request.NoOfDays,
            Budget = request.Budget,
            Traveler = request.Traveler,
            TripDataJson = jsonResult,
            CreatedAt = DateTime.UtcNow,
            Hotels = new List<Hotel>(),
            Itinerary = new List<ItineraryDay>()
        };

        // Extract Hotels
        var hotelsToken = parsedJson["hotelOptions"] ?? parsedJson["hotels"] ?? parsedJson["Hotels"];
        if (hotelsToken != null && hotelsToken.Type == JTokenType.Array)
        {
            foreach (var h in hotelsToken)
            {
                trip.Hotels.Add(new Hotel
                {
                    HotelName = h["hotelName"]?.ToString() ?? h["HotelName"]?.ToString() ?? "Unknown",
                    Address = h["hotelAddress"]?.ToString() ?? h["Address"]?.ToString() ?? "Unknown",
                    Price = h["price"]?.ToString() ?? h["Price"]?.ToString() ?? "Unknown",
                    ImageUrl = h["hotelImageUrl"]?.ToString() ?? h["ImageUrl"]?.ToString(),
                    GeoCoordinates = h["geoCoordinates"]?.ToString() ?? h["GeoCoordinates"]?.ToString(),
                    Rating = h["rating"]?.ToString() ?? h["Rating"]?.ToString(),
                    Description = h["description"]?.ToString() ?? h["Description"]?.ToString()
                });
            }
        }

        // Extract Itinerary
        var itineraryToken = parsedJson["itinerary"] ?? parsedJson["Itinerary"];
        if (itineraryToken != null)
        {
            if (itineraryToken.Type == JTokenType.Array)
            {
                // Some Gemini responses put days in an array
                int dayCounter = 1;
                foreach (var dayToken in itineraryToken)
                {
                    var day = new ItineraryDay
                    {
                        DayNumber = dayCounter++,
                        Activities = new List<PlaceActivity>()
                    };
                    
                    var planToken = dayToken["plan"] ?? dayToken["activities"];
                    if (planToken != null && planToken.Type == JTokenType.Array)
                    {
                        foreach (var act in planToken)
                        {
                            day.Activities.Add(ExtractActivity(act));
                        }
                    }
                    trip.Itinerary.Add(day);
                }
            }
            else if (itineraryToken.Type == JTokenType.Object)
            {
                // Typical format: { "day1": { "plan": [...] }, "day2": ... }
                foreach (var property in ((JObject)itineraryToken).Properties())
                {
                    var dayString = property.Name.ToLower().Replace("day", "").Trim();
                    int.TryParse(dayString, out int dayNum);
                    
                    var day = new ItineraryDay
                    {
                        DayNumber = dayNum > 0 ? dayNum : 1,
                        Activities = new List<PlaceActivity>()
                    };

                    var planToken = property.Value["plan"] ?? property.Value["activities"];
                    if (planToken != null && planToken.Type == JTokenType.Array)
                    {
                        foreach (var act in planToken)
                        {
                            day.Activities.Add(ExtractActivity(act));
                        }
                    }
                    trip.Itinerary.Add(day);
                }
            }
        }

        // 3. Save to DB
        return await _tripRepository.CreateTripAsync(trip);
    }

    private PlaceActivity ExtractActivity(JToken act)
    {
        return new PlaceActivity
        {
            PlaceName = act["placeName"]?.ToString() ?? act["PlaceName"]?.ToString() ?? "Unknown",
            PlaceDetails = act["placeDetails"]?.ToString() ?? act["PlaceDetails"]?.ToString() ?? "Unknown",
            PlaceImageUrl = act["placeImageUrl"]?.ToString() ?? act["PlaceImageUrl"]?.ToString(),
            GeoCoordinates = act["geoCoordinates"]?.ToString() ?? act["GeoCoordinates"]?.ToString(),
            TicketPricing = act["ticketPricing"]?.ToString() ?? act["TicketPricing"]?.ToString(),
            BestTimeToVisit = act["bestTimeToVisit"]?.ToString() ?? act["BestTimeToVisit"]?.ToString(),
            TimeToTravel = act["timeTravel"]?.ToString() ?? act["timeToTravel"]?.ToString()
        };
    }

    public async Task<IEnumerable<Trip>> GetUserTripsAsync(int userId)
    {
        return await _tripRepository.GetTripsByUserIdAsync(userId);
    }

    public async Task<Trip?> GetTripByExternalIdAsync(string externalId, int userId)
    {
        var trip = await _tripRepository.GetTripByExternalIdAsync(externalId);
        if (trip != null && trip.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to view this trip.");
        }
        return trip;
    }

    public async Task<bool> DeleteTripAsync(string externalId, int userId)
    {
        var trip = await _tripRepository.GetTripByExternalIdAsync(externalId);
        if (trip == null) return false;

        if (trip.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to delete this trip.");
        }

        return await _tripRepository.DeleteTripAsync(trip);
    }
}
