namespace Exc;

public interface IExc
{
    bool IsRun { get; }
    Task RunAsync(string baseDir, CancellationToken ct = default);
}