using ArcStr.Core;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ArcStr.Revit.Commands;

/// <summary>Stage 0 smoke test: proves the add-in loads and can read the open model's links.</summary>
[Transaction(TransactionMode.ReadOnly)]
public sealed class PingCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            var info = RevitEnvironment.Collect(commandData.Application.Application, doc);
            var text = EnvironmentReport.Format(info, Localizer.Current);

            AddinContext.Log.Info("Ping:" + Environment.NewLine + EnvironmentReport.Format(info, Language.English));

            var dialog = new TaskDialog(Localizer.Get("Ping.Title"))
            {
                MainInstruction = Localizer.Get("Ping.Header"),
                MainContent = text,
            };
            dialog.Show();
            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            AddinContext.Log.Error("Ping failed", ex);
            message = ex.Message;
            return Result.Failed;
        }
    }
}
