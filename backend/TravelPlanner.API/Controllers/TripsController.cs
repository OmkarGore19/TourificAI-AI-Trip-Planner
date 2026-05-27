using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using TravelPlanner.Application.DTOs;
using TravelPlanner.Application.Interfaces;

namespace TravelPlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TripsController : ControllerBase
{
    private readonly ITripService _tripService;

    public TripsController(ITripService tripService)
    {
        _tripService = tripService;
    }

    private int GetCurrentUserId()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            throw new UnauthorizedAccessException("User not found or invalid token.");
        }
        return userId;
    }

    [HttpPost("generate")]
    [EnableRateLimiting("ai-generation")]
    public async Task<IActionResult> GenerateTrip([FromBody] CreateTripRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var trip = await _tripService.GenerateAndSaveTripAsync(request, userId);
            
            // To match frontend expectations, we'll return the external ID 
            // so they can route to the trip view page.
            return Ok(new { docId = trip.ExternalId });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet]
    [EnableRateLimiting("general")]
    public async Task<IActionResult> GetUserTrips()
    {
        try
        {
            var userId = GetCurrentUserId();
            var trips = await _tripService.GetUserTripsAsync(userId);
            
            var response = trips.Select(t => new
            {
                id = t.ExternalId,
                userSelection = new
                {
                    location = new { label = t.LocationLabel },
                    noOfDays = t.NoOfDays,
                    budget = t.Budget,
                    traveler = t.Traveler
                },
                tripData = System.Text.Json.JsonDocument.Parse(t.TripDataJson)
            });

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [EnableRateLimiting("general")]
    public async Task<IActionResult> GetTrip(string id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var trip = await _tripService.GetTripByExternalIdAsync(id, userId);
            
            if (trip == null) return NotFound();

            var response = new
            {
                id = trip.ExternalId,
                userSelection = new
                {
                    location = new { label = trip.LocationLabel },
                    noOfDays = trip.NoOfDays,
                    budget = trip.Budget,
                    traveler = trip.Traveler
                },
                tripData = System.Text.Json.JsonDocument.Parse(trip.TripDataJson)
            };

            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [EnableRateLimiting("general")]
    public async Task<IActionResult> DeleteTrip(string id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var deleted = await _tripService.DeleteTripAsync(id, userId);
            
            if (!deleted) return NotFound();

            return Ok(new { message = "Trip deleted successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
