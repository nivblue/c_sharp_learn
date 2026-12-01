using MyWebApiLearning.Models;

namespace MyWebApiLearning.Services;

public interface IWeatherService
{
    IEnumerable<WeatherForecast> GetWeatherReport(CancellationToken cancellationToken);
}
