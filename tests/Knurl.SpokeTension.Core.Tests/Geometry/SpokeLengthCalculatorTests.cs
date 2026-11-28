using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Core.Geometry;

namespace Knurl.SpokeTension.Core.Tests.Geometry;

public class SpokeLengthCalculatorTests
{
    // Reference values below are computed independently (PowerShell, double precision) from the
    // same standard law-of-cosines spoke-length formula published by multiple spoke-length
    // calculators (rim hole circle radius R, hub flange circle radius r, axial offset d, angle
    // between hub/rim holes a = 4*pi*crosses/spokeCount): L = sqrt(R^2 + r^2 - 2*R*r*cos(a) + d^2).
    // This tool deliberately omits the small (~1mm) nipple-seat correction some calculators
    // subtract - see the class doc comment on SpokeLengthCalculator.

    [Fact]
    public void ComputeMm_RadialLacing_MatchesReferenceValue()
    {
        // ERD 545mm (R=272.5), PCD 40mm (r=20), offset 32mm, radial (0-cross) => degenerates to
        // sqrt(offset^2 + (R-r)^2) = sqrt(32^2 + 252.5^2) = sqrt(64780.25).
        double length = SpokeLengthCalculator.ComputeMm(erdMm: 545, pcdMm: 40, offsetMm: 32, spokeCount: 32, LacingPattern.Radial);

        Assert.Equal(254.519646, length, precision: 5);
    }

    [Fact]
    public void ComputeMm_Cross3At32Spokes_MatchesReferenceValue()
    {
        // ERD 600mm (R=300), PCD 45mm (r=22.5), offset 25mm, 32 spokes, cross-3
        // => angle = 4*pi*3/32 rad = 67.5 degrees (matches the standard published convention).
        double length = SpokeLengthCalculator.ComputeMm(erdMm: 600, pcdMm: 45, offsetMm: 25, spokeCount: 32, LacingPattern.Cross3);

        Assert.Equal(293.197926, length, precision: 5);
    }

    [Fact]
    public void ComputeMm_Cross2At36Spokes_MatchesReferenceValue()
    {
        // ERD 608mm (R=304), PCD 42mm (r=21), offset 35mm, 36 spokes, cross-2 => angle = 40 degrees.
        double length = SpokeLengthCalculator.ComputeMm(erdMm: 608, pcdMm: 42, offsetMm: 35, spokeCount: 36, LacingPattern.Cross2);

        Assert.Equal(290.346594, length, precision: 5);
    }

    [Theory]
    [InlineData(LacingPattern.Radial, 0)]
    [InlineData(LacingPattern.Cross1, 1)]
    [InlineData(LacingPattern.Cross2, 2)]
    [InlineData(LacingPattern.Cross3, 3)]
    public void CrossNumber_MapsLacingPatternCorrectly(LacingPattern lacing, int expectedCrosses)
    {
        Assert.Equal(expectedCrosses, lacing.CrossNumber());
    }

    [Fact]
    public void ComputeMm_ZeroSpokeCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SpokeLengthCalculator.ComputeMm(500, 40, 30, 0, LacingPattern.Radial));
    }

    [Fact]
    public void ComputeForSide_MissingHubOrRim_ReturnsNull()
    {
        var build = new SpokeBuild { SpokeCount = 32 };

        Assert.Null(SpokeLengthCalculator.ComputeForSide(build, WheelSide.Left));

        build.Rim = new Core.Geometry.RimGeometry(545, null);
        Assert.Null(SpokeLengthCalculator.ComputeForSide(build, WheelSide.Left)); // hub still missing
    }

    [Fact]
    public void ComputeForSide_WithGeometry_UsesCorrectOffsetPerSide()
    {
        var build = new SpokeBuild
        {
            SpokeCount = 32,
            Lacing = LacingPattern.Radial,
            Hub = new HubGeometry(CenterToFlangeLeftMm: 32, CenterToFlangeRightMm: 20, FlangePcdMm: 40, SpokeHoleCount: 32),
            Rim = new RimGeometry(ErdMm: 545, MaxSpokeTensionKgf: null),
        };

        double? left = SpokeLengthCalculator.ComputeForSide(build, WheelSide.Left);
        double? right = SpokeLengthCalculator.ComputeForSide(build, WheelSide.Right);

        Assert.NotNull(left);
        Assert.Equal(254.519646, left!.Value, precision: 5); // matches the radial reference case (offset 32)
        Assert.NotNull(right);
        Assert.True(right!.Value < left.Value); // smaller offset => shorter spoke, all else equal
    }
}
