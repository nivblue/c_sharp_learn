# Exercise 02: Review Notes & Takeaways for Interview

## What Was Done Well
- **Case-insensitive extension set:** `new HashSet<string>(StringComparer.OrdinalIgnoreCase)` handles `.LOG` / `.CSV` safely across macOS and Windows.
- **Overwrite mode for summary reports:** `new StreamWriter(reportPath, append: false)` prevents duplicate summary blocks across repeated runs while keeping the stream open across the full `foreach` loop.
- **Built-in async streaming:** `await foreach (string line in File.ReadLinesAsync(filePath, ct))` streams lines without loading whole files into memory and requires zero external NuGet packages on .NET 8+.
- **Cooperative cancellation:** Accepting `CancellationToken ct = default` and passing it into `File.ReadLinesAsync`.

## Next Step for agy
- Proceed to **Exercise 03 (`System.Text.Json`)**: DTO records, `[JsonPropertyName]`, `JsonStringEnumConverter`, `PropertyNameCaseInsensitive = true`, and `JsonSerializer.SerializeAsync`.
