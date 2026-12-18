using System.Reflection;
using ArcStr.Core;

namespace ArcStr.Revit;

/// <summary>Process-wide state shared by the application and its commands.</summary>
internal static class AddinContext
{
    public static readonly string AppDataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ArcStr");

    public static readonly FileLogger Log = new(Path.Combine(AppDataDirectory, "logs"));

    public static string AssemblyPath => Assembly.GetExecutingAssembly().Location;

    public static string Version =>
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "unknown";
}
