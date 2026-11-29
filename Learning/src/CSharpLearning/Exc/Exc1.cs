namespace Exc;
using Enums;
using Utils;

public class Exc1 : ExcBase
{
    private static readonly LogLevel[] Levels = Enum.GetValues<LogLevel>();
    private static readonly string SUMMARY_FILENAME = 
        Environment.GetEnvironmentVariable("SUMMARY_FILENAME") ?? "manifest.txt";
    private static readonly string LOG_FILENAME = 
        Environment.GetEnvironmentVariable("LOG_FILENAME") ?? "app.log";

    public override async Task RunAsync(string baseDir, CancellationToken ct = default) 
    {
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
    }
    
    static LogLevel RandomLogLevel() 
    {
        return Levels[Random.Shared.Next(Levels.Length)];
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

        await FileHelper.PrintFile(summaryFile);
    }

    static void LogToFile(StreamWriter writer, LogLevel level, string message) 
    {
        // "Format: 2026-11-26T18:00:00Z | LEVEL | Message #N"
        // isoUtc
        string nowTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        writer.WriteLine($"{nowTime} | {level} | Message: {message}");
    }
}