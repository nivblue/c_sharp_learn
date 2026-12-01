using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherRetriver
{
    Task<WeatherDto?> GetWeather(double latitude, double longitude, CancellationToken ct = default);
}
