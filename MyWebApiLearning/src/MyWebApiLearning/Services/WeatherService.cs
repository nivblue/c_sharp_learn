using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public sealed class WeatherService : IWeatherService
{
    private readonly IWeatherRetriver _retriver;

    public WeatherService(IWeatherRetriver weatherRetriver)
    {
        _retriver = weatherRetriver;
    }

    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];
    
    public async Task<WeatherDto?> GetWeatherReportDemo(CancellationToken cancellationToken = default)
    {
        // lat = 32.0853 longitude=34.7818
        double latitude = 32.0853;
        double longitude = 34.7818;
        return await GetWeatherReport(latitude, longitude, cancellationToken);
    }
    
    public async Task<WeatherDto?> GetWeatherReport(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        return await _retriver.GetWeather(latitude, longitude, cancellationToken);
    }
}
