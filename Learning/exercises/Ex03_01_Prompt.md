# Exercise 03: Strongly-Typed JSON & Stream Serialization (Prompt & Requirements)

## Goal
1. Map the `snake_case` JSON payload below into a C# `record` using `[JsonPropertyName]` and `JsonStringEnumConverter` (so `"Active"` / `"Offline"` parse into a C# `enum`).
2. Deserialize with `PropertyNameCaseInsensitive = true`.
3. Filter items where `Status == DeviceStatus.Active` and `Reading > 20.0`.
4. Stream-serialize the filtered list to `./data/active_devices.json` using `await using var fs = File.Create(...)` and `await JsonSerializer.SerializeAsync(...)` with:
   - `WriteIndented = true`
   - `PropertyNamingPolicy = JsonNamingPolicy.CamelCase`
   - `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull`
5. Read `./data/active_devices.json` back and print it to the console to verify the output shape.

## Input Payload
```json
[
  { "device_id": "D-101", "status": "Active", "reading": 24.5, "notes": null },
  { "device_id": "D-102", "status": "Offline", "reading": 29.1, "notes": "Maintenance" },
  { "device_id": "D-103", "status": "Active", "reading": 15.0, "notes": "Nominal" },
  { "device_id": "D-104", "status": "Active", "reading": 31.8, "notes": null }
]
```

## Expected Output (`active_devices.json`)
- Contains only `D-101` and `D-104`
- `notes` property is omitted because its value is `null`
