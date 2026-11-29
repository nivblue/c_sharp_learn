namespace Exc;
using Utils;

public class Exc2 : ExcBase
{
    private static readonly int MAX_FILE_SIZE = 500;
    private static readonly string REPORT_FILENAME =
         Environment.GetEnvironmentVariable("REPORT_FILENAME") ?? "search_report.txt";
    private static readonly HashSet<string> ALLOWED_FILE_EXTENSIONS = 
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".log",
            ".csv"
        };

    public override async Task RunAsync(string baseDir, CancellationToken ct = default) 
    {
        Console.WriteLine("Exec 2");

        var dataDir = Path.Combine(baseDir, "data");
        await SeedSampleFilesAsync(dataDir);

        await ReportErrors(dataDir);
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

        await FileHelper.PrintFile(reportPath);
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
}