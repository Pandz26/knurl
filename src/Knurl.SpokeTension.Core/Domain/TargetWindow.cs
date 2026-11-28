namespace Knurl.SpokeTension.Core.Domain;

/// <summary>Advisory kgf window for one side's mean tension. User-configurable per side, per build.</summary>
public sealed record TargetWindow(double MinKgf, double MaxKgf)
{
    /// <summary>Common rear drive-side target, used only as the default for a new build.</summary>
    public static readonly TargetWindow DefaultRearDriveSide = new(90, 120);

    public double Midpoint() => (MinKgf + MaxKgf) / 2.0;

    public bool Contains(double kgf) => kgf >= MinKgf && kgf <= MaxKgf;

    /// <summary>Both ends multiplied by <paramref name="factor"/> - used to carry one side's window
    /// across to the other through the dish ratio.</summary>
    public TargetWindow Scale(double factor) => new(MinKgf * factor, MaxKgf * factor);
}
