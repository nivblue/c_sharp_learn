# Exercise 04: Dynamic JSON Inspection & Mutation (`JsonNode` / `JsonArray`)

## Goal
1. Parse `incomingJson` using `JsonNode.Parse(...)` without defining any C# DTO classes.
2. Add a top-level property `"processedAt"` set to the current UTC ISO 8601 timestamp (`DateTime.UtcNow.ToString("O")`).
3. Access the `"records"` array (`as JsonArray`), remove any element where `"deleted"` is `true` (iterate backwards by index so removal doesn't shift upcoming elements), and add `"verified": true` to each remaining record object.
4. Write the mutated JSON asynchronously to `Path.Combine(baseDir, "patched.json")` with `WriteIndented = true` and print it via `FileHelper.PrintFile`.

## Input Payload
```json
{
  "batchId": "B-900",
  "metadata": { "source": "edge-gateway", "region": "il-central" },
  "records": [
    { "id": 1, "payload": "alpha", "deleted": false },
    { "id": 2, "payload": "beta", "deleted": true },
    { "id": 3, "payload": "gamma", "deleted": false }
  ]
}
```

## Expected Output (`patched.json`)
- Root contains `"batchId"`, `"metadata"`, `"records"` (only `id: 1` and `id: 3`, each having `"verified": true`), and `"processedAt"`.
