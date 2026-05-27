using Microsoft.EntityFrameworkCore;
using TravelPlanner.Application.Interfaces;
using TravelPlanner.Domain.Entities;
using TravelPlanner.Infrastructure.Data;

namespace TravelPlanner.Infrastructure.Services;

public class TripRepository : ITripRepository
{
    private readonly AppDbContext _context;

    public TripRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Trip> CreateTripAsync(Trip trip)
    {
        _context.Trips.Add(trip);
        await _context.SaveChangesAsync();
        return trip;
    }

    public async Task<IEnumerable<Trip>> GetTripsByUserIdAsync(int userId)
    {
        return await _context.Trips
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Trip?> GetTripByExternalIdAsync(string externalId)
    {
        return await _context.Trips
            .Include(t => t.Hotels)
            .Include(t => t.Itinerary)
                .ThenInclude(i => i.Activities)
            .FirstOrDefaultAsync(t => t.ExternalId == externalId);
    }

    public async Task<bool> DeleteTripAsync(Trip trip)
    {
        _context.Trips.Remove(trip);
        await _context.SaveChangesAsync();
        return true;
    }
}
