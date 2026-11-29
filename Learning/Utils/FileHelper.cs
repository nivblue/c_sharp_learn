namespace Utils;

public static class FileHelper
{
    public static async Task PrintFile(string filePath)
    {
        string content = await File.ReadAllTextAsync(filePath);
        Console.WriteLine(content);
    }
}