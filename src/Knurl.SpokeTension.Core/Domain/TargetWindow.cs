namespace Knurl.SpokeTension.Core.Domain;

/// <summary>Advisory kgf window for a side's mean tension. User-configurable per build.</summary>
public sealed record TargetWindow(double MinKgf, double MaxKgf)
{
    /// <summary>Common rear drive-side target, used only as the default for a new build.</summary>
    public static readonly TargetWindow DefaultRearDriveSide = new(90, 120);
}
