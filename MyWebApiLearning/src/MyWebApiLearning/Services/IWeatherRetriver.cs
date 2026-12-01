using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherRetriver
{
    Task<WeatherDto> GetWeather(double latitude, double longitude, int forecastDays = 7, CancellationToken ct = default);
}
