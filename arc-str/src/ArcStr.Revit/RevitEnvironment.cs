using ArcStr.Core;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;

namespace ArcStr.Revit;

/// <summary>Reads the environment facts the Core layer formats.</summary>
internal static class RevitEnvironment
{
    public static EnvironmentInfo Collect(Application app, Document? doc)
    {
        var links = doc is null ? new List<LinkSummary>() : CollectLinks(doc);
        return new EnvironmentInfo(app.VersionNumber, app.VersionBuild, AddinContext.Version, doc?.Title, links);
    }

    private static List<LinkSummary> CollectLinks(Document doc)
    {
        // Count instances per link type: one linked file can be placed several times.
        var instanceCounts = new FilteredElementCollector(doc)
            .OfClass(typeof(RevitLinkInstance))
            .Cast<RevitLinkInstance>()
            .GroupBy(i => i.GetTypeId())
            .ToDictionary(g => g.Key, g => g.Count());

        return new FilteredElementCollector(doc)
            .OfClass(typeof(RevitLinkType))
            .Cast<RevitLinkType>()
            .Where(t => !t.IsNestedLink)
            .Select(t => new LinkSummary(
                t.Name,
                RevitLinkType.IsLoaded(doc, t.Id),
                instanceCounts.TryGetValue(t.Id, out var n) ? n : 0))
            .ToList();
    }
}
