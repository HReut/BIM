using ArcStr.Core;

namespace ArcStr.Core.Tests;

public class EnvironmentReportTests
{
    private static EnvironmentInfo Info(string? title, params LinkSummary[] links) =>
        new("2026", "26.0.4.409", "0.1.0", title, links);

    [Fact]
    public void NoDocument()
    {
        var text = EnvironmentReport.Format(Info(null), Language.English);
        Assert.Contains("No model is open.", text);
    }

    [Fact]
    public void NoLinks()
    {
        var text = EnvironmentReport.Format(Info("Host"), Language.English);
        Assert.Contains("The model has no links.", text);
    }

    [Fact]
    public void ListsLinksSortedWithStateAndInstanceCount()
    {
        var text = EnvironmentReport.Format(
            Info("Host", new LinkSummary("STR.rvt", false, 1), new LinkSummary("ARC.rvt", true, 3)),
            Language.English);

        Assert.Contains("Links in model (2):", text);
        Assert.Contains("- ARC.rvt: loaded, 3 instances", text);
        Assert.Contains("- STR.rvt: not loaded, 1 instances", text);
        Assert.True(text.IndexOf("ARC.rvt", StringComparison.Ordinal) < text.IndexOf("STR.rvt", StringComparison.Ordinal));
    }

    [Fact]
    public void HebrewOutput()
    {
        var text = EnvironmentReport.Format(Info("Host", new LinkSummary("ARC.rvt", true, 1)), Language.Hebrew);
        Assert.Contains("טעון", text);
    }
}
