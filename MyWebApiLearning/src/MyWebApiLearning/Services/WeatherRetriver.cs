using System.Net.Http;
using System.Text.Json;
using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public sealed class WeatherRetriver(
    HttpClient httpClient,
    ILogger<WeatherRetriver> logger) : IWeatherRetriver
{
    public async Task<WeatherDto?> GetWeather(
        double latitude,
        double longitude,
        CancellationToken ct = default)
    {
        string endoint = $"v1/forecast?latitude={latitude}&longitude={longitude}&daily=temperature_2m_max,temperature_2m_min,weathercode&timezone=auto";
        using var response = await httpClient.GetAsync(endoint, ct);
        WeatherDto? weather = await response.Content.ReadFromJsonAsync<WeatherDto>(cancellationToken: ct);

        if (weather is null)
        {
            logger.LogError("Wether is null");
        }
        else
        {
            logger.LogInformation("wether : {weather}", JsonSerializer.Serialize(weather));
        }

        return weather;
    }
}
