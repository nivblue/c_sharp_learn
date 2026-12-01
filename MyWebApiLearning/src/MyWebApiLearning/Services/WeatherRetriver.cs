using System.Net.Http;
using System.Text.Json;
using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public sealed class WeatherRetriver(HttpClient httpClient) : IWeatherRetriver
{
    public async Task<WeatherDto> GetWeather(
        double latitude,
        double longitude,
        int forecastDays = 7,
        CancellationToken ct = default)
    {
        string endoint = $"v1/forecast?latitude={latitude}&longitude={longitude}&daily=temperature_2m_max,temperature_2m_min,weathercode&timezone=auto&forecast_days={forecastDays}";
        using var response = await httpClient.GetAsync(endoint, ct);

        response.EnsureSuccessStatusCode();
        
        WeatherDto weather = await response.Content.ReadFromJsonAsync<WeatherDto>(cancellationToken: ct) ?? 
            throw new InvalidOperationException("Open-Meteo returned an empty or invalid response.");


        if (weather.Daily.Time.Length < forecastDays)
        {
            throw new InvalidOperationException("Open-Meteo returned less days then requested = wheren't able to forecast");
        }

        return weather;
    }
}
