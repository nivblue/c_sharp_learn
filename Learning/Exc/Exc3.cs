namespace Exc;

// using System.Text.Json.Serialization;

// public enum DeviceStatus
// {
//     Active,
//     Offline
// }

// public record DeviceDto
// {
//     [JsonPropertyName("device_id")] 
//     public required string DeviceId { get; init; }

//     [JsonPropertyName("status")] 
//     public DeviceStatus Status { get; init; }

//     [JsonPropertyName("reading")] 
//     public double Reading { get; init; }

//     [JsonPropertyName("notes")] 
//     public string? Notes { get; init; }
// }

public static class Exc3
{
    // TODO:
    // 1. Define DeviceStatus enum and DeviceDto record with [JsonPropertyName] attributes
    // 2. Configure JsonSerializerOptions (case-insensitive + JsonStringEnumConverter)
    // 3. Deserialize rawJson, filter Active devices with Reading > 20.0
    // 4. Serialize filtered list asynchronously to ./data/active_devices.json (indented, camelCase, ignore nulls)
    public static async Task RunAsync(string baseDir, CancellationToken ct = default) 
    {
        
        string rawJson = """
        [
            { "device_id": "D-101", "status": "Active", "reading": 24.5, "notes": null },
            { "device_id": "D-102", "status": "Offline", "reading": 29.1, "notes": "Maintenance" },
            { "device_id": "D-103", "status": "Active", "reading": 15.0, "notes": "Nominal" },
            { "device_id": "D-104", "status": "Active", "reading": 31.8, "notes": null }
        ]
        """;

        Console.WriteLine(rawJson);

        // var readOptions = new JsonSerializerOptions
        // {
        //     PropertyNameCaseInsensitive = true,
        //     Converters = { new JsonStringEnumConverter() }
        // };

        // var devices = JsonSerializer.Deserialize<List<DeviceDto>>(rawJson, readOptions);
    }
}