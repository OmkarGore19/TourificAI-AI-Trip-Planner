using TravelPlanner.Application.DTOs;
using TravelPlanner.Domain.Entities;

namespace TravelPlanner.Application.Interfaces;

public interface ITripService
{
    Task<Trip> GenerateAndSaveTripAsync(CreateTripRequest request, int userId);
    Task<IEnumerable<Trip>> GetUserTripsAsync(int userId);
    Task<Trip?> GetTripByExternalIdAsync(string externalId, int userId);
    Task<bool> DeleteTripAsync(string externalId, int userId);
}

public interface ITripRepository
{
    Task<Trip> CreateTripAsync(Trip trip);
    Task<IEnumerable<Trip>> GetTripsByUserIdAsync(int userId);
    Task<Trip?> GetTripByExternalIdAsync(string externalId);
    Task<bool> DeleteTripAsync(Trip trip);
}
