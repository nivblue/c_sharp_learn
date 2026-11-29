namespace Exc;

using Utils;

public class Exc4 : ExcBase
{
    public override async Task RunAsync(string baseDir, CancellationToken ct = default) 
    {
        Console.WriteLine("hello world 4");
    }
}