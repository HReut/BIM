using System.IO.Compression;
using System.Text;

namespace ArcStr.Core;

/// <summary>
/// Builds the ZIP a user sends when something fails: every log file plus an
/// environment summary (Revit version, add-in version, links).
/// </summary>
public static class DiagnosticsPackage
{
    public const string EnvironmentFileName = "environment.txt";

    public static string Create(string logDirectory, string environmentSummary, string outputZipPath)
    {
        var staging = Path.Combine(Path.GetTempPath(), "arcstr-diag-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try
        {
            File.WriteAllText(Path.Combine(staging, EnvironmentFileName), environmentSummary, Encoding.UTF8);

            if (Directory.Exists(logDirectory))
            {
                var logsTarget = Path.Combine(staging, "logs");
                Directory.CreateDirectory(logsTarget);
                foreach (var log in Directory.GetFiles(logDirectory, "*.log"))
                {
                    // Copy through a shared read: today's log may still be open for append.
                    using var source = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var target = File.Create(Path.Combine(logsTarget, Path.GetFileName(log)));
                    source.CopyTo(target);
                }
            }

            if (File.Exists(outputZipPath))
                File.Delete(outputZipPath);
            ZipFile.CreateFromDirectory(staging, outputZipPath);
            return outputZipPath;
        }
        finally
        {
            try { Directory.Delete(staging, recursive: true); } catch { /* best effort */ }
        }
    }
}
