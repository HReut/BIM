using System.IO.Compression;
using ArcStr.Core;

namespace ArcStr.Core.Tests;

public sealed class DiagnosticsPackageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "arcstr-diag-test-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public void ZipContainsEnvironmentAndLogs_EvenWhileALogIsOpen()
    {
        var logs = Path.Combine(_root, "logs");
        Directory.CreateDirectory(logs);
        var logPath = Path.Combine(logs, "arcstr-20270101.log");
        File.WriteAllText(logPath, "line");

        var zip = Path.Combine(_root, "out.zip");
        using (new FileStream(logPath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
        {
            DiagnosticsPackage.Create(logs, "Revit 2026", zip);
        }

        using var archive = ZipFile.OpenRead(zip);
        var names = archive.Entries.Select(e => e.FullName.Replace('\\', '/')).ToList();
        Assert.Contains(DiagnosticsPackage.EnvironmentFileName, names);
        Assert.Contains("logs/arcstr-20270101.log", names);
    }

    [Fact]
    public void MissingLogDirectory_StillProducesZip()
    {
        Directory.CreateDirectory(_root);
        var zip = Path.Combine(_root, "out.zip");
        DiagnosticsPackage.Create(Path.Combine(_root, "nope"), "env", zip);
        Assert.True(File.Exists(zip));
    }
}
