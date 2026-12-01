using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyWebApiLearning.Models;

public sealed record Forecast
{
    [JsonPropertyName("date")]
    public required string Date { get; init; }

    [JsonPropertyName("minTempC")]
    public double MinTempC { get; init; }

    [JsonPropertyName("maxTempC")]
    public double MaxTempC { get; init; }

    [JsonPropertyName("weatherCode")]
    public int WeatherCode { get; init; }

    [JsonPropertyName("summary")]
    public string? Summary { get; init; }
}

public sealed record WeatherResponse
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    [JsonPropertyName("timezone")]
    public required string TimeZone { get; init; }

    [JsonPropertyName("forecast")]
    public required Forecast[] Forecast { get; init; }
}