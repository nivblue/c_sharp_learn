namespace Exc;

using Utils;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Diagnostics.CodeAnalysis;

public class Exc4 : ExcBase
{
    private static readonly string OUTPUT_FILENAME = 
        Environment.GetEnvironmentVariable("OUTPUT_FILENAME") ?? "patched.json";

    // TODO:
    // 1. Parse incomingJson into a JsonNode (JsonObject)
    // 2. Add "processedAt" UTC timestamp at root
    // 3. Remove items in "records" where deleted == true, and add "verified": true to remaining items
    // 4. Write indented JSON to ./data/patched.json and print it
    public override async Task RunAsync(string baseDir, CancellationToken ct = default) 
    {
        string incomingJson = """
        {
          "batchId": "B-900",
          "metadata": { "source": "edge-gateway", "region": "il-central" },
          "records": [
            { "id": 1, "payload": "alpha", "deleted": false },
            { "id": 2, "payload": "beta", "deleted": true },
            { "id": 3, "payload": "gamma", "deleted": false }
          ]
        }
        """;

        // Best case - use the TryParseJsonObject
        var resultJson = ModifyJson(incomingJson);

        await WriteJsonToFile(baseDir, resultJson, ct);

        Console.WriteLine("hello world 4");
    }

    static JsonObject? ModifyJson(string incomingJson)
    {
        if (!TryParseJsonObject(incomingJson, out JsonObject? jsonObject))
        {
            Console.WriteLine("Error! Not able to parse root JsonObject");
            return null;
        }

        jsonObject["processedAt"] = DateTimeOffset.UtcNow.ToString("O");

        if (jsonObject["records"] is JsonArray recordsArray)
        {
            var kept = new List<JsonNode?>(recordsArray.Count);

            foreach (JsonNode? record in recordsArray)
            {
                if (record is not JsonObject recordObj) continue;

                bool isDeleted = recordObj.TryGetPropertyValue("deleted", out JsonNode? deletedNode)
                    && deletedNode is JsonValue deletedVal
                    && deletedVal.TryGetValue<bool>(out bool deleted)
                    && deleted;
                
                if (!isDeleted)
                {
                    recordObj["verified"] = true;
                    kept.Add(recordObj);
                }
            }

            // Clear() detaches all items from devicesArray in O(N) without cloning
            recordsArray.Clear();

            // Re-attaching already-detached nodes is O(1) amortized per item -> O(N) total
            foreach (JsonNode? item in kept)
            {
                recordsArray.Add(item);
            }
        }

        return jsonObject;
    }

    static async Task WriteJsonToFile(string baseDir, JsonObject? jsonObject, CancellationToken ct = default)
    {
        if (jsonObject is null) return;
        
        string outputJsonFilePath = Path.Combine(baseDir, OUTPUT_FILENAME);

        var writeOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        await using (FileStream createStream = File.Create(outputJsonFilePath))
        {
            await JsonSerializer.SerializeAsync(createStream, jsonObject, writeOptions, ct);
        }

        await FileHelper.PrintFile(outputJsonFilePath, ct);
    }

    static bool TryParseJsonObject(
        string? rawJson,
        [NotNullWhen(true)] out JsonObject? jsonObject,
        bool caseInsensitive = true)
    {
        jsonObject = null;

        if (string.IsNullOrWhiteSpace(rawJson))
            return false;

        try
        {
            var nodeOptions = new JsonNodeOptions
            {
                PropertyNameCaseInsensitive = caseInsensitive
            };

            // Pattern matching avoids InvalidOperationException when root is [...] or a primitive
            if (JsonNode.Parse(rawJson, nodeOptions) is JsonObject parsed)
            {
                jsonObject = parsed;
                return true;
            }

            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}