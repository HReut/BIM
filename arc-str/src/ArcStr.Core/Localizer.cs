namespace ArcStr.Core;

/// <summary>
/// UI and report strings in Hebrew (default) and English.
/// Kept as code rather than .resx so a unit test can assert that every key
/// exists in both languages; a missing translation fails the build in CI.
/// </summary>
public static class Localizer
{
    private static readonly Dictionary<string, string> He = new()
    {
        ["Ribbon.Tab"] = "ARC-STR",
        ["Ribbon.Panel"] = "תיאום",
        ["Ping.Button"] = "בדיקת\nחיבור",
        ["Ping.Tooltip"] = "בודק שהתוסף נטען ומציג את ה-Links במודל הפתוח",
        ["Diag.Button"] = "חבילת\nאבחון",
        ["Diag.Tooltip"] = "אורז לוגים ופרטי סביבה לקובץ ZIP על שולחן העבודה",
        ["Ping.Title"] = "בדיקת חיבור",
        ["Ping.NoDocument"] = "אין מודל פתוח.",
        ["Ping.Header"] = "התוסף נטען בהצלחה",
        ["Ping.RevitVersion"] = "גרסת Revit",
        ["Ping.AddinVersion"] = "גרסת התוסף",
        ["Ping.Document"] = "מודל פתוח",
        ["Ping.Links"] = "Links במודל",
        ["Ping.NoLinks"] = "אין Links במודל.",
        ["Ping.Loaded"] = "טעון",
        ["Ping.NotLoaded"] = "לא טעון",
        ["Ping.Instances"] = "מופעים",
        ["Diag.Title"] = "חבילת אבחון",
        ["Diag.Created"] = "נוצר קובץ:",
        ["Diag.Failed"] = "יצירת חבילת האבחון נכשלה:",
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["Ribbon.Tab"] = "ARC-STR",
        ["Ribbon.Panel"] = "Coordination",
        ["Ping.Button"] = "Connection\nCheck",
        ["Ping.Tooltip"] = "Checks that the add-in loaded and lists the links in the open model",
        ["Diag.Button"] = "Diagnostics\nPackage",
        ["Diag.Tooltip"] = "Packs logs and environment details into a ZIP file on the desktop",
        ["Ping.Title"] = "Connection Check",
        ["Ping.NoDocument"] = "No model is open.",
        ["Ping.Header"] = "The add-in loaded successfully",
        ["Ping.RevitVersion"] = "Revit version",
        ["Ping.AddinVersion"] = "Add-in version",
        ["Ping.Document"] = "Open model",
        ["Ping.Links"] = "Links in model",
        ["Ping.NoLinks"] = "The model has no links.",
        ["Ping.Loaded"] = "loaded",
        ["Ping.NotLoaded"] = "not loaded",
        ["Ping.Instances"] = "instances",
        ["Diag.Title"] = "Diagnostics Package",
        ["Diag.Created"] = "File created:",
        ["Diag.Failed"] = "Creating the diagnostics package failed:",
    };

    public static Language Current { get; set; } = Language.Hebrew;

    public static IReadOnlyCollection<string> HebrewKeys => He.Keys;

    public static IReadOnlyCollection<string> EnglishKeys => En.Keys;

    public static string Get(string key) => Get(key, Current);

    /// <summary>Unknown keys return the key itself, so a gap is visible rather than a crash.</summary>
    public static string Get(string key, Language language)
    {
        var table = language == Language.Hebrew ? He : En;
        return table.TryGetValue(key, out var value) ? value : key;
    }
}
