using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherRetriver
{
    Task<WeatherDto> GetWeather(double latitude, double longitude, int forecast_days = 7, CancellationToken ct = default);
}
