using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherService
{
    Task<WeatherDto?> GetWeatherReportDemo(CancellationToken cancellationToken = default);
    
    Task<WeatherDto?> GetWeatherReport(double latitude, double longitude, CancellationToken cancellationToken = default);
}
