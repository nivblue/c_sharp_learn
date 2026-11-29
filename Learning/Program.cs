using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    private static readonly LogLevel[] Levels = Enum.GetValues<LogLevel>();
    private static readonly int MAX_FILE_SIZE = 500;
    private static readonly string SUMMARY_FILENAME = 
        Environment.GetEnvironmentVariable("SUMMARY_FILENAME") ?? "manifest.txt";
    private static readonly string LOG_FILENAME = 
        Environment.GetEnvironmentVariable("LOG_FILENAME") ?? "app.log";
    private static readonly string REPORT_FILENAME =
         Environment.GetEnvironmentVariable("REPORT_FILENAME") ?? "search_report.txt";
    private static readonly HashSet<string> ALLOWED_FILE_EXTENSIONS = 
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".log",
            ".csv"
        };

    static async Task Main(string[] args)
    {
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

        Console.WriteLine("Starting...");
        var baseDir = Path.Combine(AppContext.BaseDirectory, "data");

        Console.WriteLine("Exec 1");

        string currentYear=DateTime.UtcNow.ToString("yyyy");
        string folderPath = Path.Combine(baseDir, currentYear, "logs");
        string filePath = Path.Combine(folderPath, "config.txt");
        string appFilePath = Path.Combine(folderPath, LOG_FILENAME);

        DirectoryInfo dir = Directory.CreateDirectory(folderPath);
        File.WriteAllText(filePath, "Log started.");

        // Use 'using' to immediately release the file lock after creation
        using (StreamWriter writer = new StreamWriter(appFilePath))
        {
            for (int i = 0; i < 50_000; i++) {
                LogToFile(writer, RandomLogLevel(), "hello wolrd");
            }
        }

        await SummarizeLogs(folderPath);

        // ============
        // |  EXEC 2. |
        // ============

        Console.WriteLine("Exec 2");

        var dataDir = Path.Combine(baseDir, "data");
        await SeedSampleFilesAsync(dataDir);

        await ReportErrors(dataDir);

        Console.WriteLine("Ended!");
    }

    static async Task ReportErrors(string dataDir)
    {
        string reportPath = Path.Combine(dataDir, REPORT_FILENAME);
        int totalErrors = 0;
        using (var reportWriter = new StreamWriter(reportPath, append: false))
        {
            foreach (string file in FindAllNestedFiles(dataDir))
            {
                Console.WriteLine($"Looking at found file: {Path.GetFileName(file)}");

                int errorCount = await CountErrorsInFile(file);
                totalErrors += errorCount;

                reportWriter.WriteLine($"{file}: {errorCount} errors");
            }

            reportWriter.WriteLine($"Total ERROR lines: {totalErrors}");
        }

        await PrintFile(reportPath);
    }

    static bool FileFilter(string filePath)
    {
        if (!ALLOWED_FILE_EXTENSIONS.Contains(Path.GetExtension(filePath)))
            return false;

        var info = new FileInfo(filePath);
        return info.Length > MAX_FILE_SIZE;
    }

    static async Task<int> CountErrorsInFile(string filePath, CancellationToken ct = default) 
    {
        // Option A: Built-in BCL (works on .NET 8/9/10 with zero external NuGet packages)
        int count = 0;
        await foreach (string line in File.ReadLinesAsync(filePath, ct))
        {
            if (line.Contains("ERROR", StringComparison.Ordinal))
            {
                count++;
            }
        }
        return count;

        // Option B: Declarative LINQ style (native in .NET 10 BCL; requires System.Linq.Async package on .NET 8/9)
        // return await File.ReadLinesAsync(filePath, ct)
        //     .CountAsync(line => line.Contains("ERROR", StringComparison.Ordinal), ct);
    }

    static string[] FindAllNestedFiles(string folderPath)
    {
        return Directory
            .EnumerateFiles(folderPath, "*", SearchOption.AllDirectories)
            .Where(FileFilter)
            .ToArray();
    }

    static async Task SeedSampleFilesAsync(string root)
    {
        Directory.CreateDirectory(Path.Combine(root, "subA", "nested"));
        Directory.CreateDirectory(Path.Combine(root, "subB"));

        await File.WriteAllTextAsync(Path.Combine(root, "subA", "tiny.log"), "ERROR: too small\n");
        await File.WriteAllTextAsync(Path.Combine(root, "subA", "ignore.tmp"), new string('X', 2000));

        var bigLines = Enumerable.Range(1, 40)
            .Select(i => i % 4 == 0 ? $"Line {i}: ERROR database timeout" : $"Line {i}: INFO heartbeat ok");
        await File.WriteAllLinesAsync(Path.Combine(root, "subA", "nested", "service.log"), bigLines);
        await File.WriteAllLinesAsync(Path.Combine(root, "subB", "metrics.csv"), bigLines);
    }

    static LogLevel RandomLogLevel() 
    {
        return Levels[Random.Shared.Next(Levels.Length)];
    }

    static async Task PrintFile(string filePath)
    {
        string content = await File.ReadAllTextAsync(filePath);
        Console.WriteLine(content);
    }

    static async Task SummarizeLogs(string folderPath) 
    {
        string summaryFile = Path.Combine(folderPath, SUMMARY_FILENAME);
        string logFile = Path.Combine(folderPath, LOG_FILENAME);
        var fileInfo = new FileInfo(logFile);
        long byteSize = fileInfo.Length;
        using (StreamWriter writer = new StreamWriter(summaryFile))
        {
            writer.WriteLine($"{byteSize}");
        }

        await PrintFile(summaryFile);
    }

    static void LogToFile(StreamWriter writer, LogLevel level, string message) 
    {
        // "Format: 2026-11-26T18:00:00Z | LEVEL | Message #N"
        // isoUtc
        string nowTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        writer.WriteLine($"{nowTime} | {level} | Message: {message}");
    }
}