// User's completed solution for Exercise 01
class Program 
{
    private static readonly LogLevel[] Levels = Enum.GetValues<LogLevel>();
    private static readonly string SUMMARY_FILENAME = 
        Environment.GetEnvironmentVariable("SUMMARY_FILENAME") ?? "manifest.txt";
    private static readonly string LOG_FILENAME = 
        Environment.GetEnvironmentVariable("LOG_FILENAME") ?? "app.log";

    static void Main(string[] args)
    {
        Console.WriteLine("Starting...");
        
        string currentYear = DateTime.UtcNow.ToString("yyyy");
        var baseDir = Path.Combine(AppContext.BaseDirectory, "data");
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

        SummarizeLogs(folderPath);

        Console.WriteLine("Ended!");
    }

    private static LogLevel RandomLogLevel() 
    {
        return Levels[Random.Shared.Next(Levels.Length)];
    }

    private static void PrintFile(string filePath)
    {
        string content = File.ReadAllText(filePath);
        Console.WriteLine(content);
    }

    private static void SummarizeLogs(string folderPath) 
    {
        string summaryFile = Path.Combine(folderPath, SUMMARY_FILENAME);
        string logFile = Path.Combine(folderPath, LOG_FILENAME);
        var fileInfo = new FileInfo(logFile);
        long byteSize = fileInfo.Length;
        using (StreamWriter writer = new StreamWriter(summaryFile))
        {
            writer.WriteLine($"{byteSize}");
        }

        PrintFile(summaryFile);
    }

    private static void LogToFile(StreamWriter writer, LogLevel level, string message) 
    {
        string nowTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        writer.WriteLine($"{nowTime} | {level} | Message: {message}");
    }
}
