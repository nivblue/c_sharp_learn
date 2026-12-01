using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherService
{
    Task<WeatherResponse> GetWeatherReportDemo(CancellationToken cancellationToken = default);
    
    Task<WeatherResponse> GetWeatherReport(double latitude, double longitude, int forecastDays, CancellationToken cancellationToken = default);
}
