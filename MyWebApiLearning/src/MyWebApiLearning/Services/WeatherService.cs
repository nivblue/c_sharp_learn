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
        int forecast_days = 7;
        return await GetWeatherReport(latitude, longitude, forecast_days, cancellationToken);
    }
    
    public async Task<WeatherResponse> GetWeatherReport(double latitude, double longitude, int forecast_days, CancellationToken cancellationToken = default)
    {   
        WeatherDto weather = await _retriver.GetWeather(latitude, longitude, forecast_days, cancellationToken);

        _logger.LogInformation("Received weather {weather}", JsonSerializer.Serialize(weather));

        return ConvertToWeatherResponse(weather);
    }

    private WeatherResponse ConvertToWeatherResponse(WeatherDto weather)
    {
        Daily dailyForecasts = weather.Daily;

        // change to request forecast - make a validation out of it
        int forecast_days = dailyForecasts.Time.Length;
        Forecast[] forecasts = new Forecast[forecast_days];
        for (int i = 0; i < forecast_days; i++)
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
