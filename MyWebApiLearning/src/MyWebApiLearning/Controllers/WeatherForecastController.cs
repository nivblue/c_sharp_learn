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

    public WeatherForecastController(
        IWeatherService weatherService
    )
    {
        _service = weatherService;
    }

    [HttpGet("GetWeatherForecastDemo")]
    public async Task<ActionResult<WeatherResponse>> GetWeatherForecastDemo(CancellationToken cancellationToken)
    {
        try 
        {
            var weather = await _service.GetWeatherReportDemo(cancellationToken);

            return Ok(weather);
        }
        catch
        {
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
            var (latitude, longitude, forecast_days) = query;

            var weather = await _service.GetWeatherReport(
                query.Latitude!.Value,
                query.Longitude!.Value,
                forecast_days,
                cancellationToken);

            return Ok(weather);
        }
        catch
        {
            return Problem(
                title: "Upstream weather data unavailable",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
}
