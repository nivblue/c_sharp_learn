using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherService
{
    Task<WeatherResponse> GetWeatherReportDemo(CancellationToken cancellationToken = default);
    
    Task<WeatherResponse> GetWeatherReport(double latitude, double longitude, int forecast_days, CancellationToken cancellationToken = default);
}
