using Microsoft.AspNetCore.Mvc;
using MyWebApiLearning.Models;
using MyWebApiLearning.Services;
using System.ComponentModel.DataAnnotations;

namespace MyWebApiLearning.Controllers;

public sealed record CoordinatesQuery(
    [Required, Range(-90, 90)] double? Latitude,
    [Required, Range(-180, 180)] double? Longitude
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
    public async Task<ActionResult<WeatherDto>> GetWeatherForecastDemo(CancellationToken cancellationToken)
    {
        var weather = await _service.GetWeatherReportDemo(cancellationToken);

        if (weather is null)
        {
            return Problem(
                title: "Upstream weather data unavailable",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }

        return Ok(weather);
    }


    //   4. Input Validation & ActionResult<T>
    // • Accept latitude and longitude as query parameters (e.g., GET /WeatherForecast/live?latitude=32.08&longitude=34.78).
    // Validate that latitude is between -90 and 90, and longitude is between -180 and 180. Return 400 Bad Request if invalid.

    [HttpGet("GetWeatherForecast")]
    public async Task<ActionResult<WeatherDto>> GetWeatherForecast(
        [FromQuery] CoordinatesQuery query, 
        CancellationToken cancellationToken)
    {
        var (latitude, longitude) = query;

        WeatherDto? weather = await _service.GetWeatherReport(
            query.Latitude!.Value,
            query.Longitude!.Value,
            cancellationToken);

        if (weather is null)
        {
            return Problem(
                title: "Upstream weather data unavailable",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }

        return Ok(weather);
    }
}
