using Microsoft.AspNetCore.Mvc;
using MyWebApiLearning.Models;
using MyWebApiLearning.Services;
using System.ComponentModel.DataAnnotations;

namespace MyWebApiLearning.Controllers;

public sealed record CoordinatesQuery(
    [Required, Range(-90, 90)] double? Latitude,
    [Required, Range(-180, 180)] double? Longitude,
    [Range(1, 16)] int ForecastDays = 7
);

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController : ControllerBase
{
    private readonly IWeatherService _service;
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(
        IWeatherService weatherService,
        ILogger<WeatherForecastController> logger
    )
    {
        _service = weatherService;
        _logger = logger;
    }

    [HttpGet("GetWeatherForecastDemo")]
    public async Task<ActionResult<WeatherResponse>> GetWeatherForecastDemo(CancellationToken cancellationToken)
    {
        try 
        {
            var weather = await _service.GetWeatherReportDemo(cancellationToken);

            return Ok(weather);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to fetch weather for ({Latitude}, {Longitude}) for {ForecastDays} days",
                query.Latitude,
                query.Longitude,
                query.ForecastDays
            );

            return Problem(
                title: "Upstream weather data unavailable",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [HttpGet("GetWeatherForecast")]
    public async Task<ActionResult<WeatherResponse>> GetWeatherForecast(
        [FromQuery] CoordinatesQuery query, 
        CancellationToken cancellationToken)
    {
        try 
        {
            var weather = await _service.GetWeatherReport(
                query.Latitude!.Value,
                query.Longitude!.Value,
                query.ForecastDays,
                cancellationToken);

            return Ok(weather);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to fetch weather for ({Latitude}, {Longitude}) for {ForecastDays} days",
                query.Latitude,
                query.Longitude,
                query.ForecastDays
            );

            return Problem(
                title: "Upstream weather data unavailable",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
}
