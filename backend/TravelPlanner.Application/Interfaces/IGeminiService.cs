using TravelPlanner.Application.DTOs;

namespace TravelPlanner.Application.Interfaces;

public interface IGeminiService
{
    Task<string> GenerateTripPlanAsync(CreateTripRequest request);
}
