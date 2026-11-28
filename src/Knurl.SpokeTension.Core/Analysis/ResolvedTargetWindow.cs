using Knurl.SpokeTension.Core.Domain;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>Where a side's effective target window came from.</summary>
public enum TargetWindowBasis
{
    /// <summary>Entered directly for this side (typed in, or applied from a preset).</summary>
    Entered,

    /// <summary>Carried across from the other side's entered window, scaled by the dish ratio the
    /// hub's flange offsets predict.</summary>
    DerivedFromDish,
}

/// <summary>A side's effective target window and how it was arrived at.</summary>
public sealed record ResolvedTargetWindow(TargetWindow Window, TargetWindowBasis Basis);
