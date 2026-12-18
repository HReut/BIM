namespace ArcStr.Core;

/// <summary>
/// Revit stores every length internally in decimal feet. All user-facing values
/// (tolerances, report numbers) are millimetres, so conversion happens only here.
/// </summary>
public static class Units
{
    public const double MmPerFoot = 304.8;

    public static double FeetToMm(double feet) => feet * MmPerFoot;

    public static double MmToFeet(double mm) => mm / MmPerFoot;
}
