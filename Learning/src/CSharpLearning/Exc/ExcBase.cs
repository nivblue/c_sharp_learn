namespace Exc;

public abstract class ExcBase : IExc
{
    public bool IsRun { get; init; } = false;

    public abstract Task RunAsync(string baseDir, CancellationToken ct = default);
}