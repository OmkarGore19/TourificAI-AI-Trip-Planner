using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TravelPlanner.Application.Interfaces;

namespace TravelPlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly IPlacesService _placesService;

    public PlacesController(IPlacesService placesService)
    {
        _placesService = placesService;
    }

    public class PlacePhotoRequest
    {
        public string TextQuery { get; set; }
    }

    [HttpPost("photo")]
    [EnableRateLimiting("general")]
    public async Task<IActionResult> GetPlacePhoto([FromBody] PlacePhotoRequest request)
    {
        Console.WriteLine($"[DEBUG] Received photo request with TextQuery: '{request?.TextQuery}'");
        if (string.IsNullOrWhiteSpace(request?.TextQuery))
        {
            return BadRequest(new { message = "TextQuery is required." });
        }

        try
        {
            var url = await _placesService.GetPlacePhotoUrlAsync(request.TextQuery);
            if (string.IsNullOrEmpty(url))
            {
                return NotFound(new { message = "No photo found for the given query." });
            }

            return Ok(new { photoUrl = url });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
