using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyWebApiLearning.Models;

public sealed record DailyUnits
{
    [JsonPropertyName("time")]
    public string? time;

    [JsonPropertyName("temperature_2m_max")]
    public string? temperature_2m_max { get; init; }

    [JsonPropertyName("temperature_2m_min")]
    public string? temperature_2m_min { get; init; }

    [JsonPropertyName("weathercode")]
    public string? weathercode { get; init; }
}

public sealed record Daily
{
    [JsonPropertyName("time")]
    public required string[] time { get; init; }
    
    [JsonPropertyName("temperature_2m_max")]
    public required double[] temperature_2m_max { get; init; }

    [JsonPropertyName("temperature_2m_min")]
    public required double[] temperature_2m_min { get; init; }

    [JsonPropertyName("weathercode")]
    public required int[] weathercode { get; init; }
}

public sealed record WeatherDto
{
    [JsonPropertyName("latitude")]
    public double latitude { get; init; }
    
    [JsonPropertyName("longitude")]
    public double longitude { get; init; }

    [JsonPropertyName("generationtime_ms")]
    public double generationtimeMs { get; init; }

    [JsonPropertyName("utc_offset_seconds")]
    public int utc_offset_seconds { get; init; }

    [JsonPropertyName("timezone")]
    public string? timezone { get; init; }

    [JsonPropertyName("timezone_abbreviation")]
    public string? timezone_abbreviation { get; init; }

    [JsonPropertyName("elevation")]
    public double elevation { get; init; }

    [JsonPropertyName("daily_units")]
    public required DailyUnits daily_units { get; init; }

    [JsonPropertyName("daily")]
    public required Daily daily { get; init; }
}
