using MyWebApiLearning.Models;
using System.Text.Json;

namespace MyWebApiLearning.Services;

public sealed class WeatherService : IWeatherService
{
    private readonly IWeatherRetriver _retriver;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(IWeatherRetriver weatherRetriver, ILogger<WeatherService> logger)
    {
        _retriver = weatherRetriver;
        _logger = logger;
    }
    
    public async Task<WeatherResponse> GetWeatherReportDemo(CancellationToken cancellationToken = default)
    {
        // lat = 32.0853 longitude=34.7818
        double latitude = 32.0853;
        double longitude = 34.7818;
        int forecastDays = 7;
        return await GetWeatherReport(latitude, longitude, forecastDays, cancellationToken);
    }
    
    public async Task<WeatherResponse> GetWeatherReport(double latitude, double longitude, int forecastDays, CancellationToken cancellationToken = default)
    {   
        WeatherDto weather = await _retriver.GetWeather(latitude, longitude, forecastDays, cancellationToken);

        _logger.LogInformation("Received weather {weather}", JsonSerializer.Serialize(weather));

        return ConvertToWeatherResponse(weather);
    }

    private static WeatherResponse ConvertToWeatherResponse(WeatherDto weather)
    {
        Daily dailyForecasts = weather.Daily;

        // change to request forecast - make a validation out of it
        int forecastDays = dailyForecasts.Time.Length;
        Forecast[] forecasts = new Forecast[forecastDays];
        for (int i = 0; i < forecastDays; i++)
        {
            forecasts[i] = new Forecast
            {
                Date = dailyForecasts.Time[i],
                MinTempC = dailyForecasts.Temperature2mMin[i],
                MaxTempC = dailyForecasts.Temperature2mMax[i],
                WeatherCode = dailyForecasts.WeatherCode[i],
                Summary = ""
            };
        }

        return new WeatherResponse
        {
            Latitude = weather.Latitude,
            Longitude = weather.Longitude,
            TimeZone = weather.TimeZone ?? "",
            Forecast = forecasts
        };
    }
}
