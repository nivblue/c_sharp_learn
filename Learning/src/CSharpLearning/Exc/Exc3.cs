namespace Exc;

using System.Text.Json;
using System.Text.Json.Serialization;
using Utils;

public enum DeviceStatus
{
    Active,
    Offline
}

public record DeviceDto
{
    [JsonPropertyName("device_id")] 
    public required string DeviceId { get; init; }

    [JsonPropertyName("status")] 
    public DeviceStatus Status { get; init; }

    [JsonPropertyName("reading")] 
    public double Reading { get; init; }

    [JsonPropertyName("notes")] 
    public string? Notes { get; init; }
}

public class Exc3 : ExcBase
{
    private static readonly double MIN_READING = 20.0;
    private static readonly string DEVICES_FILENAME = 
        Environment.GetEnvironmentVariable("DEVICES_FILENAME") ?? "active_devices.json";

    // TODO:
    // 1. Define DeviceStatus enum and DeviceDto record with [JsonPropertyName] attributes
    // 2. Configure JsonSerializerOptions (case-insensitive + JsonStringEnumConverter)
    // 3. Deserialize rawJson, filter Active devices with Reading > 20.0
    // 4. Serialize filtered list asynchronously to ./data/active_devices.json (indented, camelCase, ignore nulls)
    public override async Task RunAsync(string baseDir, CancellationToken ct = default) 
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

        var devices = JsonToDevices(rawJson);

        foreach(var device in devices)
        {
            Console.WriteLine(device);
        }

        await SerializeToFile(baseDir, devices, ct);
    }

    static DeviceDto[] JsonToDevices(string rawJson)
    {
        var readOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        var devices = JsonSerializer.Deserialize<List<DeviceDto>>(rawJson, readOptions) ?? [];

        return devices.Where(d => d.Status == DeviceStatus.Active && d.Reading > MIN_READING).ToArray();
    }

    static async Task SerializeToFile(string baseDir, DeviceDto[] devices, CancellationToken ct = default) 
    {
        Directory.CreateDirectory(baseDir); // just in case
        string jsonFile = Path.Combine(baseDir, DEVICES_FILENAME);

        var writeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new JsonStringEnumConverter() }
        };

        await using (FileStream createStream = File.Create(jsonFile))
        {
            await JsonSerializer.SerializeAsync(createStream, devices, writeOptions, ct);
        }

        await FileHelper.PrintFile(jsonFile, ct);
    }
}