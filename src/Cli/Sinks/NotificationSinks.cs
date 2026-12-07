using Core.Abstractions;

namespace Cli.Sinks;

public sealed class ConsoleSink : INotificationSink
{
    public void Notify(string message) => Console.WriteLine(message);
}

public sealed class FileSink(string path) : INotificationSink
{
    private readonly string _path = Path.GetFullPath(path);

    public void Notify(string message)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.AppendAllText(_path, $"{DateTimeOffset.Now:HH:mm:ss} {message}{Environment.NewLine}");
    }
}