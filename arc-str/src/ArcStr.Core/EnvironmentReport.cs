using System.Text;

namespace ArcStr.Core;

/// <summary>One linked model type in the open document.</summary>
public sealed record LinkSummary(string Name, bool IsLoaded, int InstanceCount);

/// <summary>What the connection check found. Filled by the Revit layer, formatted here.</summary>
public sealed record EnvironmentInfo(
    string RevitVersion,
    string RevitBuild,
    string AddinVersion,
    string? DocumentTitle,
    IReadOnlyList<LinkSummary> Links);

public static class EnvironmentReport
{
    public static string Format(EnvironmentInfo info, Language language)
    {
        string T(string key) => Localizer.Get(key, language);

        var sb = new StringBuilder();
        sb.AppendLine($"{T("Ping.RevitVersion")}: {info.RevitVersion} ({info.RevitBuild})");
        sb.AppendLine($"{T("Ping.AddinVersion")}: {info.AddinVersion}");

        if (info.DocumentTitle is null)
        {
            sb.AppendLine(T("Ping.NoDocument"));
            return sb.ToString();
        }

        sb.AppendLine($"{T("Ping.Document")}: {info.DocumentTitle}");
        sb.AppendLine();

        if (info.Links.Count == 0)
        {
            sb.AppendLine(T("Ping.NoLinks"));
            return sb.ToString();
        }

        sb.AppendLine($"{T("Ping.Links")} ({info.Links.Count}):");
        foreach (var link in info.Links.OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase))
        {
            var state = link.IsLoaded ? T("Ping.Loaded") : T("Ping.NotLoaded");
            sb.AppendLine($"- {link.Name}: {state}, {link.InstanceCount} {T("Ping.Instances")}");
        }

        return sb.ToString();
    }
}
