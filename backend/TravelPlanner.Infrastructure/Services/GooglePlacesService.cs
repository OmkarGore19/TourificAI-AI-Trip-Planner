using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using TravelPlanner.Application.Interfaces;

namespace TravelPlanner.Infrastructure.Services;

public class GooglePlacesService : IPlacesService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly IMemoryCache _cache;

    public GooglePlacesService(HttpClient httpClient, IConfiguration config, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _apiKey = config["ExternalApis:GooglePlaceApiKey"] ?? throw new ArgumentNullException("GooglePlaceApiKey");
        _cache = cache;
    }

    public async Task<string?> GetPlacePhotoUrlAsync(string textQuery)
    {
        var cacheKey = $"place_photo:{textQuery.ToLowerInvariant()}";

        if (_cache.TryGetValue(cacheKey, out string? cachedUrl))
        {
            return cachedUrl;
        }

        var requestBody = new
        {
            textQuery = textQuery
        };

        var jsonBody = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "https://places.googleapis.com/v1/places:searchText")
        {
            Content = content
        };
        
        requestMessage.Headers.Add("X-Goog-Api-Key", _apiKey);
        requestMessage.Headers.Add("X-Goog-FieldMask", "places.photos,places.displayName,places.id");

        var response = await _httpClient.SendAsync(requestMessage);
        
        if (!response.IsSuccessStatusCode)
        {
            return null; // Return null gracefully instead of crashing the whole trip load
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        var parsedResponse = JObject.Parse(responseJson);

        var places = parsedResponse["places"];
        if (places != null && places.HasValues)
        {
            var firstPlace = places[0];
            var photos = firstPlace?["photos"];
            
            if (photos != null && photos.HasValues)
            {
                var photoName = photos[0]?["name"]?.ToString();
                if (!string.IsNullOrEmpty(photoName))
                {
                    var photoUrl = $"https://places.googleapis.com/v1/{photoName}/media?maxHeightPx=1000&maxWidthPx=1000&key={_apiKey}";
                    
                    // Cache the photo URL for 24 hours
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromHours(24))
                        .SetSize(1); // Takes up 1 unit of our size limit (1024)

                    _cache.Set(cacheKey, photoUrl, cacheOptions);
                    
                    return photoUrl;
                }
            }
        }

        return null;
    }
}
