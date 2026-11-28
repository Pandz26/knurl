using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Analysis;

/// <summary>
/// Works out each side's effective target window. A dished wheel's two sides are supposed to run
/// different tensions (docs/wheel-theory.md, dish section), so one window can never be applied to
/// both. A side either has its own entered window, or - when it is
/// <see cref="SpokeBuild.DerivedTargetWindowSide"/> - takes the other side's entered window scaled
/// by the force-balance ratio T_left / T_right = offset_right / offset_left. When that derivation
/// isn't possible (no hub geometry, or no window on the other side) the side has no window at all,
/// rather than silently borrowing the other side's.
/// </summary>
public static class TargetWindowResolver
{
    public static ResolvedTargetWindow? Resolve(SpokeBuild build, WheelSide side)
    {
        ArgumentNullException.ThrowIfNull(build);

        // Simple mode balances each side around its own average only - entered windows are kept
        // on the build (so switching back to Advanced restores them) but not applied.
        if (build.Mode == BuildMode.Simple) return null;

        if (build.DerivedTargetWindowSide != side)
        {
            return build.GetEnteredTargetWindow(side) is { } entered
                ? new ResolvedTargetWindow(entered, TargetWindowBasis.Entered)
                : null;
        }

        var otherSide = side == WheelSide.Left ? WheelSide.Right : WheelSide.Left;
        if (build.GetEnteredTargetWindow(otherSide) is not { } source) return null;
        if (build.Hub is not { CenterToFlangeLeftMm: > 0, CenterToFlangeRightMm: > 0 } hub) return null;

        double leftToRight = DishCalculator.ExpectedLeftToRightRatioPercent(hub) / 100.0;
        double factor = side == WheelSide.Left ? leftToRight : 1.0 / leftToRight;
        return new ResolvedTargetWindow(source.Scale(factor), TargetWindowBasis.DerivedFromDish);
    }
}
