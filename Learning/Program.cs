using System.Text.Json;
using System.Text.Json.Serialization;
using Exc;
using Utils;

Console.WriteLine("Starting...");
var baseDir = Path.Combine(AppContext.BaseDirectory, "data");

// Console.WriteLine("Exc 1: ");
// await Exc1.RunAsync(baseDir);

// Console.WriteLine("Exc 2: ");
// await Exc2.RunAsync(baseDir);

Console.WriteLine("Exc 3: ");
await Exc3.RunAsync(baseDir);

Console.WriteLine("Ended!");