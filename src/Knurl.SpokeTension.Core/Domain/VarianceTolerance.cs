namespace Knurl.SpokeTension.Core.Domain;

/// <summary>Selectable spread around the mean used to derive each side's pass/fail limits.</summary>
public enum VarianceTolerance
{
    Ten,
    Fifteen,
    Twenty,
    TwentyFive,
}

public static class VarianceToleranceExtensions
{
    public static double ToFraction(this VarianceTolerance tolerance) => tolerance switch
    {
        VarianceTolerance.Ten => 0.10,
        VarianceTolerance.Fifteen => 0.15,
        VarianceTolerance.Twenty => 0.20,
        VarianceTolerance.TwentyFive => 0.25,
        _ => throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "Unknown variance tolerance."),
    };
}
