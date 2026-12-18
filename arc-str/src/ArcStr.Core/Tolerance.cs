namespace ArcStr.Core;

/// <summary>
/// Pass/fail comparison of two lengths in millimetres.
/// A user tolerance of 0 means "no allowed deviation beyond numeric noise":
/// a fixed internal epsilon absorbs floating-point error from Revit's
/// feet-based geometry, so 0 does not flag differences of a millionth of a mm.
/// </summary>
public static class Tolerance
{
    /// <summary>Internal numeric epsilon, in millimetres. Not user-configurable.</summary>
    public const double EpsilonMm = 0.1;

    public static bool Within(double measuredMm, double requiredMm, double toleranceMm)
    {
        if (toleranceMm < 0)
            throw new ArgumentOutOfRangeException(nameof(toleranceMm), "Tolerance cannot be negative.");

        return Math.Abs(measuredMm - requiredMm) <= toleranceMm + EpsilonMm;
    }
}
