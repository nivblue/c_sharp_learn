namespace Exc;

using System.Text.Json;
using System.Text.Json.Nodes;
using Utils;

public static class Exc4
{
    public static async Task RunAsync(string baseDir, CancellationToken ct = default)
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

        // TODO:
        // 1. Parse incomingJson into a JsonNode (JsonObject)
        // 2. Add "processedAt" UTC timestamp at root
        // 3. Remove items in "records" where deleted == true, and add "verified": true to remaining items
        // 4. Write indented JSON to ./data/patched.json and print it
    }
}
