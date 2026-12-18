using ArcStr.Core;

namespace ArcStr.Core.Tests;

public sealed class FileLoggerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "arcstr-test-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void WritesDailyFileWithLevel()
    {
        var logger = new FileLogger(_dir, () => new DateTime(2027, 1, 1, 9, 30, 0));
        logger.Info("hello");
        logger.Error("boom", new InvalidOperationException("detail"));

        var path = Path.Combine(_dir, "arcstr-20270101.log");
        var text = File.ReadAllText(path);
        Assert.Contains("[INFO] hello", text);
        Assert.Contains("[ERROR] boom", text);
        Assert.Contains("detail", text);
    }

    [Fact]
    public void NeverThrows_EvenWhenDirectoryIsInvalid()
    {
        // A path under an existing *file* cannot be created as a directory.
        Directory.CreateDirectory(_dir);
        var file = Path.Combine(_dir, "not-a-dir");
        File.WriteAllText(file, "x");

        var logger = new FileLogger(Path.Combine(file, "logs"));
        var ex = Record.Exception(() => logger.Info("should be swallowed"));
        Assert.Null(ex);
    }
}
