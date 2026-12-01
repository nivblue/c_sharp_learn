using Microsoft.AspNetCore.Mvc;
using MyWebApiLearning.Models;
using MyWebApiLearning.Services;

namespace MyWebApiLearning.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController : ControllerBase
{
    private readonly IWeatherService _service;

    public WeatherForecastController(
        IWeatherService weatherService
    )
    {
        _service = weatherService;
    }

    [HttpGet("GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get(CancellationToken cancellationToken)
    {
        return _service.GetWeatherReport(cancellationToken);
    }
}
