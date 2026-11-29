# Exercise 04: `JsonNode` & `JsonDocument` Offline Cheat Sheet

## When to Use `JsonNode` vs. `JsonDocument` vs. DTOs
- **`JsonSerializer.Deserialize<T>` (DTOs):** Best when the schema is known, strongly typed, and reused across the app.
- **`JsonDocument` (`System.Text.Json`):** Read-only, high-performance DOM (`IDisposable` — always `using var doc = JsonDocument.Parse(json);`). Great for plucking 1–2 fields out of a massive response without allocating objects.
- **`JsonNode` / `JsonObject` / `JsonArray` (`System.Text.Json.Nodes`):** Mutable JSON tree. Ideal in a 2-hour assignment when you need to patch, filter, or enrich an incoming JSON payload without modeling 30 nested classes.

## Key `JsonNode` Patterns to Remember
- **Parse & cast:** `JsonObject root = JsonNode.Parse(incomingJson)!.AsObject();`
- **Add/overwrite property:** `root["processedAt"] = DateTime.UtcNow.ToString("O");`
- **Safe array access & backwards removal:**
  ```csharp
  if (root["records"] is JsonArray records)
  {
      for (int i = records.Count - 1; i >= 0; i--)
      {
          if (records[i] is JsonObject item)
          {
              if (item["deleted"]?.GetValue<bool>() == true)
              {
                  records.RemoveAt(i);
              }
              else
              {
                  item["verified"] = true;
              }
          }
      }
  }
  ```
- **Serialize mutated tree:** `root.ToJsonString(new JsonSerializerOptions { WriteIndented = true })` or `await JsonSerializer.SerializeAsync(fs, root, writeOptions, ct)`.
- **Note for `agy`:** Exercise 04 is the user's current active exercise (unsolved). Present `Ex04_01_Prompt.md` and `Ex04_02_StarterCode.cs` and wait for the user's implementation before revealing any solution.
