using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyWebApiLearning.Models;

public sealed record DailyUnits
{
    [JsonPropertyName("time")]
    public string? Time { get; init; }

    [JsonPropertyName("temperature_2m_min")]
    public string? Temperature2mMin { get; init; }

    [JsonPropertyName("temperature_2m_max")]
    public string? Temperature2mMax { get; init; }

    [JsonPropertyName("weathercode")]
    public string? WeatherCode { get; init; }
}

public sealed record Daily
{
    [JsonPropertyName("time")]
    public required string[] Time { get; init; }

    [JsonPropertyName("temperature_2m_min")]
    public required double[] Temperature2mMin { get; init; }
    
    [JsonPropertyName("temperature_2m_max")]
    public required double[] Temperature2mMax { get; init; }

    [JsonPropertyName("weathercode")]
    public required int[] WeatherCode { get; init; }
}

public sealed record WeatherDto
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }
    
    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    [JsonPropertyName("generationtime_ms")]
    public double GenerationtimeMs { get; init; }

    [JsonPropertyName("utc_offset_seconds")]
    public int UtcOffsetSeconds { get; init; }

    [JsonPropertyName("timezone")]
    public string? TimeZone { get; init; }

    [JsonPropertyName("timezone_abbreviation")]
    public string? TimezoneAbbreviation { get; init; }

    [JsonPropertyName("elevation")]
    public double Elevation { get; init; }

    [JsonPropertyName("daily_units")]
    public required DailyUnits DailyUnits { get; init; }

    [JsonPropertyName("daily")]
    public required Daily Daily { get; init; }
}
