// Starter template for Exercise 03 (System.Text.Json)
using System.Text.Json;
using System.Text.Json.Serialization;

string rawJson = """
[
  { "device_id": "D-101", "status": "Active", "reading": 24.5, "notes": null },
  { "device_id": "D-102", "status": "Offline", "reading": 29.1, "notes": "Maintenance" },
  { "device_id": "D-103", "status": "Active", "reading": 15.0, "notes": "Nominal" },
  { "device_id": "D-104", "status": "Active", "reading": 31.8, "notes": null }
]
""";

// TODO:
// 1. Define DeviceStatus enum and DeviceDto record with [JsonPropertyName] attributes
// 2. Configure JsonSerializerOptions (case-insensitive + JsonStringEnumConverter)
// 3. Deserialize rawJson, filter Active devices with Reading > 20.0
// 4. Serialize filtered list asynchronously to ./data/active_devices.json (indented, camelCase, ignore nulls)
// 5. Read back and print ./data/active_devices.json
