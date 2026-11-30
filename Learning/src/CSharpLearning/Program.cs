using System.Text.Json;
using System.Text.Json.Serialization;
using Exc;
using Utils;

Console.WriteLine("Starting...");
var baseDir = Path.Combine(AppContext.BaseDirectory, "data");

IExc[] exercies = 
[
    new Exc1(),
    new Exc2(),
    new Exc3(),
    new Exc4 { IsRun = true }
];

foreach(var exc in exercies.Where(e => e.IsRun))
{
    await exc.RunAsync(baseDir);
}
Console.WriteLine("Ended!");