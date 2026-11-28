using Knurl.SpokeTension.Core.Analysis;
using Knurl.SpokeTension.Core.Correction;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Tests.Analysis;

public class TargetWindowResolverTests
{
    // A typical dished rear hub: left (non-drive) flange 36mm from centre, right (drive) 19mm.
    // Force balance: T_left / T_right = 19 / 36 ≈ 0.5278.
    private static readonly HubGeometry DishedHub = new(CenterToFlangeLeftMm: 36, CenterToFlangeRightMm: 19, FlangePcdMm: 45, SpokeHoleCount: 32);

    [Fact]
    public void NewBuild_DerivesLeftFromRight_ByDefault()
    {
        var build = new SpokeBuild();

        Assert.Equal(WheelSide.Left, build.DerivedTargetWindowSide);
        Assert.Equal(TargetWindow.DefaultRearDriveSide, build.RightTargetWindow);
        Assert.Null(build.LeftTargetWindow);
    }

    [Fact]
    public void DerivedSide_ScalesTheOtherSidesWindowByTheDishRatio()
    {
        var build = new SpokeBuild { Hub = DishedHub, RightTargetWindow = new TargetWindow(90, 120), DerivedTargetWindowSide = WheelSide.Left };

        var resolved = TargetWindowResolver.Resolve(build, WheelSide.Left);

        Assert.NotNull(resolved);
        Assert.Equal(TargetWindowBasis.DerivedFromDish, resolved.Basis);
        Assert.Equal(90 * 19.0 / 36.0, resolved.Window.MinKgf, precision: 9);
        Assert.Equal(120 * 19.0 / 36.0, resolved.Window.MaxKgf, precision: 9);
    }

    [Fact]
    public void DerivedRightSide_UsesTheInverseRatio()
    {
        // Mirror image: the high-tension flange is on the left this time.
        var hub = new HubGeometry(CenterToFlangeLeftMm: 19, CenterToFlangeRightMm: 36, FlangePcdMm: 45, SpokeHoleCount: 32);
        var build = new SpokeBuild { Hub = hub, LeftTargetWindow = new TargetWindow(90, 120), DerivedTargetWindowSide = WheelSide.Right };

        var resolved = TargetWindowResolver.Resolve(build, WheelSide.Right);

        Assert.NotNull(resolved);
        Assert.Equal(90 * 19.0 / 36.0, resolved.Window.MinKgf, precision: 9);
        Assert.Equal(120 * 19.0 / 36.0, resolved.Window.MaxKgf, precision: 9);
    }

    [Fact]
    public void DerivedSide_WithoutHubGeometry_HasNoWindow_RatherThanBorrowingTheOtherSides()
    {
        var build = new SpokeBuild { RightTargetWindow = new TargetWindow(90, 120), DerivedTargetWindowSide = WheelSide.Left };

        Assert.Null(TargetWindowResolver.Resolve(build, WheelSide.Left));
    }

    [Fact]
    public void DerivedSide_WithNoWindowOnTheOtherSide_HasNoWindow()
    {
        var build = new SpokeBuild { Hub = DishedHub, RightTargetWindow = null, DerivedTargetWindowSide = WheelSide.Left };

        Assert.Null(TargetWindowResolver.Resolve(build, WheelSide.Left));
    }

    [Fact]
    public void EnteredSide_UsesItsOwnWindow_EvenWhenHubGeometryIsKnown()
    {
        var build = new SpokeBuild
        {
            Hub = DishedHub,
            LeftTargetWindow = new TargetWindow(55, 70),
            RightTargetWindow = new TargetWindow(90, 120),
            DerivedTargetWindowSide = null,
        };

        var left = TargetWindowResolver.Resolve(build, WheelSide.Left);

        Assert.NotNull(left);
        Assert.Equal(TargetWindowBasis.Entered, left.Basis);
        Assert.Equal(new TargetWindow(55, 70), left.Window);
    }

    [Fact]
    public void ProperlyDishedRearWheel_NonDriveSideIsNotFlagged_NorToldToTightenToDriveSideTension()
    {
        // Regression: one window used to judge both sides, so a correctly dished non-drive side
        // (~53% of drive-side tension) was always "outside the target window" and its corrections
        // aimed at the drive-side midpoint - advice that would pull the rim off-centre.
        var build = new SpokeBuild
        {
            SpokeCount = 32,
            EntryMode = EntryMode.DirectKgf,
            Hub = DishedHub,
            RightTargetWindow = new TargetWindow(90, 120),
            DerivedTargetWindowSide = WheelSide.Left,
        };
        build.Right.Readings.AddRange(Enumerable.Repeat<double?>(110.0, 16));
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(58.0, 16)); // 110 × 19/36 ≈ 58.1

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var advisories = WheelAdvisor.GetAdvisories(build, analysis);

        Assert.False(analysis.Left.IsMeanOutsideTargetWindow);
        Assert.DoesNotContain(advisories, a => a.Code == "outside-target-window");

        var (targetKgf, basis) = CorrectionAdvisor.ResolveTarget(analysis.Left);
        Assert.Equal(CorrectionTargetBasis.SideMean, basis);
        Assert.Equal(58.0, targetKgf, precision: 9);
    }

    [Fact]
    public void UnderTensionedNonDriveSide_CorrectsTowardItsOwnDerivedMidpoint_NotTheDriveSides()
    {
        var build = new SpokeBuild
        {
            SpokeCount = 32,
            EntryMode = EntryMode.DirectKgf,
            Hub = DishedHub,
            RightTargetWindow = new TargetWindow(90, 120),
            DerivedTargetWindowSide = WheelSide.Left,
        };
        build.Right.Readings.AddRange(Enumerable.Repeat<double?>(110.0, 16));
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(30.0, 16)); // well below the derived 47.5-63.3

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var (targetKgf, basis) = CorrectionAdvisor.ResolveTarget(analysis.Left);

        Assert.Equal(CorrectionTargetBasis.TargetWindowMidpoint, basis);
        Assert.Equal(105.0 * 19.0 / 36.0, targetKgf, precision: 9); // derived midpoint, ≈ 55.4 - not 105
    }

    [Fact]
    public void SideWithReadingsButNoWindow_GetsAnInfoAdvisory_AndNoWindowWarning()
    {
        var build = new SpokeBuild { SpokeCount = 16, EntryMode = EntryMode.DirectKgf, DerivedTargetWindowSide = WheelSide.Left };
        build.Left.Readings.AddRange(Enumerable.Repeat<double?>(10.0, 8));

        var analysis = WheelAnalyzer.Analyze(build, profile: null);
        var advisories = WheelAdvisor.GetAdvisories(build, analysis);

        Assert.Null(analysis.Left.TargetWindow);
        Assert.Contains(advisories, a => a.Code == "no-target-window" && a.Side == WheelSide.Left);
        Assert.DoesNotContain(advisories, a => a.Code == "outside-target-window" && a.Side == WheelSide.Left);
    }
}
