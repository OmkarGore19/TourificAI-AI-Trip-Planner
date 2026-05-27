using System.ComponentModel.DataAnnotations;

namespace TravelPlanner.Application.DTOs;

public class CreateTripRequest
{
    [Required]
    public string Location { get; set; }

    [Required]
    [Range(1, 30)]
    public int NoOfDays { get; set; }

    [Required]
    public string Budget { get; set; }

    [Required]
    public string Traveler { get; set; }
}
