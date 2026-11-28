using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Services;

namespace Knurl.SpokeTension.Tests.Services;

public class BuildStorageServiceTests
{
    [Fact]
    public void Import_LegacySingleWindow_RearBuild_MovesItToDriveSide_AndDerivesNonDrive()
    {
        const string legacy = """
            { "Name": "Old rear", "WheelType": "Rear", "TargetWindow": { "MinKgf": 100, "MaxKgf": 125 } }
            """;

        var build = BuildStorageService.ImportJson(legacy);

        Assert.NotNull(build);
        Assert.Equal(new TargetWindow(100, 125), build.RightTargetWindow);
        Assert.Null(build.LeftTargetWindow);
        Assert.Equal(WheelSide.Left, build.DerivedTargetWindowSide);
    }

    [Fact]
    public void Import_LegacySingleWindow_FrontRimBrakeBuild_AppliesItToBothSides()
    {
        const string legacy = """
            { "Name": "Old front", "WheelType": "FrontRimBrake", "TargetWindow": { "MinKgf": 80, "MaxKgf": 100 } }
            """;

        var build = BuildStorageService.ImportJson(legacy);

        Assert.NotNull(build);
        Assert.Equal(new TargetWindow(80, 100), build.RightTargetWindow);
        Assert.Equal(new TargetWindow(80, 100), build.LeftTargetWindow);
        Assert.Null(build.DerivedTargetWindowSide);
    }

    [Fact]
    public void ExportThenImport_RoundTripsPerSideWindows_IncludingAClearedOne()
    {
        var original = new SpokeBuild
        {
            Name = "Round trip",
            LeftTargetWindow = new TargetWindow(55, 70),
            RightTargetWindow = null,
            DerivedTargetWindowSide = null,
        };

        var imported = BuildStorageService.ImportJson(BuildStorageService.ExportJson(original));

        Assert.NotNull(imported);
        Assert.Equal(new TargetWindow(55, 70), imported.LeftTargetWindow);
        Assert.Null(imported.RightTargetWindow);
        Assert.Null(imported.DerivedTargetWindowSide);
    }

    [Fact]
    public void Import_InvalidJson_ReturnsNull()
    {
        Assert.Null(BuildStorageService.ImportJson("{ not json"));
    }
}
