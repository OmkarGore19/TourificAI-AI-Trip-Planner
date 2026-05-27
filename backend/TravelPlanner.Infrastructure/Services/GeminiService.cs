using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using TravelPlanner.Application.DTOs;
using TravelPlanner.Application.Interfaces;

namespace TravelPlanner.Infrastructure.Services;

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["ExternalApis:GeminiApiKey"] ?? throw new ArgumentNullException("GeminiApiKey");
    }

    public async Task<string> GenerateTripPlanAsync(CreateTripRequest request)
    {
        var prompt = $"Generate Travel Plan for Location: {request.Location}, for {request.NoOfDays} Days for {request.Traveler} with a {request.Budget} budget, give me Hotels options list with HotelName, Hotel address, Price, hotel image url, geo coordinates, rating, descriptions and suggest itinerary with placeName, Place Details, Place Image Url, Geo Coordinates, ticket Pricing, Time travel each of the location for {request.NoOfDays} days with each day plan with best time to visit in JSON format.";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.7,
                topP = 0.95,
                topK = 64,
                maxOutputTokens = 8192,
                responseMimeType = "application/json"
            }
        };

        var jsonBody = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash:generateContent?key={_apiKey}";
        
        var response = await _httpClient.PostAsync(url, content);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Failed to generate trip from Gemini API");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        
        // Parse the response to extract the actual JSON text from Gemini
        var parsedResponse = JObject.Parse(responseJson);
        var textContent = parsedResponse["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

        if (string.IsNullOrEmpty(textContent))
        {
            throw new Exception("Invalid response format from Gemini");
        }

        return textContent; // This is a JSON string of the itinerary
    }
}
