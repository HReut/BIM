using ArcStr.Core;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ArcStr.Revit.Commands;

/// <summary>Packs logs and environment details into a ZIP on the desktop, for sending when something fails.</summary>
[Transaction(TransactionMode.ReadOnly)]
public sealed class DiagnosticsCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            var info = RevitEnvironment.Collect(commandData.Application.Application, doc);
            var summary = EnvironmentReport.Format(info, Language.English)
                          + $"{Environment.NewLine}.NET runtime: {Environment.Version}"
                          + $"{Environment.NewLine}OS: {Environment.OSVersion}";

            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var zipPath = Path.Combine(desktop, $"ArcStr-diagnostics-{DateTime.Now:yyyyMMdd-HHmmss}.zip");

            AddinContext.Log.Info("Creating diagnostics package: " + zipPath);
            DiagnosticsPackage.Create(AddinContext.Log.Directory, summary, zipPath);

            TaskDialog.Show(Localizer.Get("Diag.Title"), $"{Localizer.Get("Diag.Created")}{Environment.NewLine}{zipPath}");
            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            AddinContext.Log.Error("Diagnostics package failed", ex);
            TaskDialog.Show(Localizer.Get("Diag.Title"), $"{Localizer.Get("Diag.Failed")}{Environment.NewLine}{ex.Message}");
            return Result.Failed;
        }
    }
}
