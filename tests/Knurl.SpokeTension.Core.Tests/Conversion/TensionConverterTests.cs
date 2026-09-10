using Knurl.SpokeTension.Core.Conversion;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Tests.Conversion;

public class TensionConverterTests
{
    // Ascending reading, ascending kgf.
    private static readonly SpokeProfile Increasing = Profile(
        (10, 50), (15, 70), (20, 100), (25, 160));

    // Ascending reading, descending kgf - exercises the direction-agnostic inverse.
    private static readonly SpokeProfile Decreasing = Profile(
        (10, 200), (15, 150), (20, 100), (25, 50));

    private static SpokeProfile Profile(params (double Reading, double Kgf)[] points) => new()
    {
        Id = "test",
        DisplayName = "Test",
        Description = "Test profile",
        CalibrationPoints = points.Select(p => new CalibrationPoint(p.Reading, p.Kgf)).ToList(),
    };

    [Theory]
    [InlineData(10, 50)]
    [InlineData(15, 70)]
    [InlineData(20, 100)]
    [InlineData(25, 160)]
    public void ToKgf_AtCalibrationPoint_ReturnsExactValue(double reading, double expectedKgf)
    {
        var result = TensionConverter.ToKgf(Increasing, reading);

        Assert.True(result.IsOk);
        Assert.Equal(expectedKgf, result.Value, precision: 9);
    }

    [Theory]
    [InlineData(12.5, 60)]   // midpoint of (10,50)-(15,70)
    [InlineData(17.5, 85)]   // midpoint of (15,70)-(20,100)
    [InlineData(22.5, 130)]  // midpoint of (20,100)-(25,160)
    public void ToKgf_BetweenCalibrationPoints_InterpolatesLinearly(double reading, double expectedKgf)
    {
        var result = TensionConverter.ToKgf(Increasing, reading);

        Assert.True(result.IsOk);
        Assert.Equal(expectedKgf, result.Value, precision: 9);
    }

    [Fact]
    public void ToKgf_BelowMinReading_ReturnsBelowRange()
    {
        var result = TensionConverter.ToKgf(Increasing, 9.5);

        Assert.False(result.IsOk);
        Assert.Equal(ConversionStatus.BelowRange, result.Status);
    }

    [Fact]
    public void ToKgf_AboveMaxReading_ReturnsAboveRange()
    {
        var result = TensionConverter.ToKgf(Increasing, 25.5);

        Assert.False(result.IsOk);
        Assert.Equal(ConversionStatus.AboveRange, result.Status);
    }

    [Theory]
    [InlineData(10, 200)]
    [InlineData(15, 150)]
    [InlineData(20, 100)]
    [InlineData(25, 50)]
    public void ToKgf_OnDecreasingCurve_AtCalibrationPoint_ReturnsExactValue(double reading, double expectedKgf)
    {
        var result = TensionConverter.ToKgf(Decreasing, reading);

        Assert.True(result.IsOk);
        Assert.Equal(expectedKgf, result.Value, precision: 9);
    }

    [Fact]
    public void ToReading_OnDecreasingCurve_Interpolates()
    {
        // Midpoint of (15,150)-(20,100) => kgf 125 should map back to reading 17.5.
        var result = TensionConverter.ToReading(Decreasing, 125);

        Assert.True(result.IsOk);
        Assert.Equal(17.5, result.Value, precision: 9);
    }

    [Fact]
    public void ToReading_OnDecreasingCurve_AboveTableMaxKgf_ReturnsAboveRange()
    {
        // Table's max kgf is 200 (at reading 10); higher kgf can't be represented.
        var result = TensionConverter.ToReading(Decreasing, 250);

        Assert.False(result.IsOk);
        Assert.Equal(ConversionStatus.AboveRange, result.Status);
    }

    [Fact]
    public void ToReading_OnDecreasingCurve_BelowTableMinKgf_ReturnsBelowRange()
    {
        // Table's min kgf is 50 (at reading 25); lower kgf can't be represented.
        var result = TensionConverter.ToReading(Decreasing, 10);

        Assert.False(result.IsOk);
        Assert.Equal(ConversionStatus.BelowRange, result.Status);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(12.5)]
    [InlineData(17.5)]
    [InlineData(22.5)]
    [InlineData(25)]
    public void RoundTrip_ToKgfThenToReading_RecoversOriginalReading(double reading)
    {
        var kgf = TensionConverter.ToKgf(Increasing, reading);
        Assert.True(kgf.IsOk);

        var roundTripped = TensionConverter.ToReading(Increasing, kgf.Value);

        Assert.True(roundTripped.IsOk);
        Assert.Equal(reading, roundTripped.Value, precision: 9);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(17.5)]
    [InlineData(25)]
    public void RoundTrip_OnDecreasingCurve_RecoversOriginalReading(double reading)
    {
        var kgf = TensionConverter.ToKgf(Decreasing, reading);
        Assert.True(kgf.IsOk);

        var roundTripped = TensionConverter.ToReading(Decreasing, kgf.Value);

        Assert.True(roundTripped.IsOk);
        Assert.Equal(reading, roundTripped.Value, precision: 9);
    }

    [Fact]
    public void EnsureValidCalibration_FewerThanTwoPoints_Throws()
    {
        var points = new[] { new CalibrationPoint(10, 50) };

        Assert.Throws<ArgumentException>(() => TensionConverter.EnsureValidCalibration(points));
    }

    [Fact]
    public void EnsureValidCalibration_NonAscendingReadings_Throws()
    {
        var points = new[]
        {
            new CalibrationPoint(10, 50),
            new CalibrationPoint(10, 70),
        };

        Assert.Throws<ArgumentException>(() => TensionConverter.EnsureValidCalibration(points));
    }

    [Fact]
    public void EnsureValidCalibration_NonMonotonicKgf_Throws()
    {
        var points = new[]
        {
            new CalibrationPoint(10, 50),
            new CalibrationPoint(15, 70),
            new CalibrationPoint(20, 60),
        };

        Assert.Throws<ArgumentException>(() => TensionConverter.EnsureValidCalibration(points));
    }

    [Fact]
    public void RoundToReadingStep_RoundsToNearestHalf()
    {
        Assert.Equal(12.5, TensionConverter.RoundToReadingStep(12.3));
        Assert.Equal(12.5, TensionConverter.RoundToReadingStep(12.26));
        Assert.Equal(13.0, TensionConverter.RoundToReadingStep(12.76));
    }
}
