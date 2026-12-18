using ArcStr.Core;
using ArcStr.Revit.Commands;
using Autodesk.Revit.UI;

namespace ArcStr.Revit;

/// <summary>Entry point Revit calls at startup (registered in the .addin manifest).</summary>
public sealed class App : IExternalApplication
{
    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            AddinContext.Log.Info(
                $"Startup. Add-in {AddinContext.Version}, Revit {application.ControlledApplication.VersionNumber} " +
                $"({application.ControlledApplication.VersionBuild}), runtime {Environment.Version}");

            var tab = Localizer.Get("Ribbon.Tab");
            application.CreateRibbonTab(tab);
            var panel = application.CreateRibbonPanel(tab, Localizer.Get("Ribbon.Panel"));

            AddButton<PingCommand>(panel, "ArcStr.Ping", "Ping.Button", "Ping.Tooltip");
            AddButton<DiagnosticsCommand>(panel, "ArcStr.Diagnostics", "Diag.Button", "Diag.Tooltip");

            return Result.Succeeded;
        }
        catch (Exception ex)
        {
            AddinContext.Log.Error("Startup failed", ex);
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        AddinContext.Log.Info("Shutdown.");
        return Result.Succeeded;
    }

    private static void AddButton<TCommand>(RibbonPanel panel, string name, string textKey, string tooltipKey)
        where TCommand : IExternalCommand
    {
        var data = new PushButtonData(name, Localizer.Get(textKey), AddinContext.AssemblyPath, typeof(TCommand).FullName)
        {
            ToolTip = Localizer.Get(tooltipKey),
        };
        panel.AddItem(data);
    }
}
