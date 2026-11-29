namespace Utils;

public static class FileHelper
{
    public static async Task PrintFile(string filePath, CancellationToken ct = default)
    {
        string content = await File.ReadAllTextAsync(filePath);
        Console.WriteLine(content);
    }
}