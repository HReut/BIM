using System.Text;

namespace ArcStr.Core;

/// <summary>
/// Minimal daily-file logger. It never throws: a logging failure must not
/// take down a command running inside Revit.
/// </summary>
public sealed class FileLogger
{
    private readonly object _lock = new();
    private readonly Func<DateTime> _clock;

    public FileLogger(string directory, Func<DateTime>? clock = null)
    {
        Directory = directory;
        _clock = clock ?? (() => DateTime.Now);
    }

    public string Directory { get; }

    public string CurrentFilePath => Path.Combine(Directory, $"arcstr-{_clock():yyyyMMdd}.log");

    public void Info(string message) => Write("INFO", message);

    public void Warn(string message) => Write("WARN", message);

    public void Error(string message, Exception? exception = null) =>
        Write("ERROR", exception is null ? message : $"{message}{Environment.NewLine}{exception}");

    private void Write(string level, string message)
    {
        try
        {
            var line = $"{_clock():yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}";
            lock (_lock)
            {
                System.IO.Directory.CreateDirectory(Directory);
                File.AppendAllText(CurrentFilePath, line, Encoding.UTF8);
            }
        }
        catch
        {
            // Swallowed by design; see class summary.
        }
    }
}
