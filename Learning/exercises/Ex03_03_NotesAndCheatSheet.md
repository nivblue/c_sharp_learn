# Exercise 03: System.Text.Json Offline Cheat Sheet & Notes

## Why This Matters on Wednesday (Dec 2, 2026)
In a closed environment with no NuGet/internet access, rely **100% on built-in `System.Text.Json`** rather than `Newtonsoft.Json`.

## Key APIs & Options to Remember
- **Namespaces:** `System.Text.Json` and `System.Text.Json.Serialization`
- **Snake-case mapping:** `[JsonPropertyName("device_id")]` overrides `PropertyNamingPolicy` during both deserialization and serialization.
- **String enums:** Add `new JsonStringEnumConverter()` to `options.Converters` (or decorate the enum/property with `[JsonConverter(typeof(JsonStringEnumConverter))]`).
- **Stream serialization (avoids giant intermediate strings):**
  ```csharp
  await using var fs = File.Create(outputPath);
  await JsonSerializer.SerializeAsync(fs, filteredDevices, writeOptions);
  ```
- **Note for `agy`:** Exercise 03 is the user's current active exercise (not yet solved—present `Ex03_01_Prompt.md` and `Ex03_02_StarterCode.cs` and wait for the user's implementation before revealing a solution).
