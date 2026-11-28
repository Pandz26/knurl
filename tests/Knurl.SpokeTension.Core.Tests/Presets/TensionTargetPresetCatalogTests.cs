using System.Text.Json;
using Knurl.SpokeTension.Core.Presets;

namespace Knurl.SpokeTension.Core.Tests.Presets;

public class TensionTargetPresetCatalogTests
{
    private const string ValidJson = """
        {
          "presets": [
            {
              "id": "rim-brake-alloy",
              "displayName": "Rim-brake alloy clincher",
              "minKgf": 90,
              "maxKgf": 120,
              "source": "Some Manufacturer's technical manual.",
              "sourceUrl": "https://example.com/technical-manual.pdf",
              "note": "Always defer to the rim manufacturer's stated maximum tension."
            }
          ]
        }
        """;

    private const string StubJson = """
        {
          "presets": [
            {
              "id": "carbon-clincher",
              "displayName": "Carbon clincher",
              "minKgf": null,
              "maxKgf": null,
              "source": "No figures given deliberately - carbon tension limits are set per rim by its layup.",
              "sourceUrl": null,
              "note": "Enter your rim manufacturer's stated maximum tension."
            }
          ]
        }
        """;

    [Fact]
    public void Parse_ValidJson_ReturnsPresetWithAllFields()
    {
        var presets = TensionTargetPresetCatalog.Parse(ValidJson);

        var preset = Assert.Single(presets);
        Assert.Equal("rim-brake-alloy", preset.Id);
        Assert.Equal("Rim-brake alloy clincher", preset.DisplayName);
        Assert.Equal(90, preset.MinKgf);
        Assert.Equal(120, preset.MaxKgf);
        Assert.Equal("https://example.com/technical-manual.pdf", preset.SourceUrl);
        Assert.Contains("manufacturer", preset.Note);
    }

    [Fact]
    public void Parse_StubPresetWithNoFigures_ParsesSuccessfully()
    {
        var presets = TensionTargetPresetCatalog.Parse(StubJson);

        var preset = Assert.Single(presets);
        Assert.Null(preset.MinKgf);
        Assert.Null(preset.MaxKgf);
        Assert.Null(preset.SourceUrl);
        Assert.Contains("layup", preset.Source);
    }

    [Fact]
    public void Parse_OnlyOneOfMinMaxSet_Throws()
    {
        const string json = """
            { "presets": [ { "id": "bad", "displayName": "Bad", "minKgf": 90, "maxKgf": null, "source": "x", "note": "x" } ] }
            """;

        Assert.Throws<ArgumentException>(() => TensionTargetPresetCatalog.Parse(json));
    }

    [Fact]
    public void Parse_MinGreaterThanOrEqualMax_Throws()
    {
        const string json = """
            { "presets": [ { "id": "bad", "displayName": "Bad", "minKgf": 120, "maxKgf": 120, "source": "x", "note": "x" } ] }
            """;

        Assert.Throws<ArgumentException>(() => TensionTargetPresetCatalog.Parse(json));
    }

    [Fact]
    public void Parse_NonPositiveKgf_Throws()
    {
        const string json = """
            { "presets": [ { "id": "bad", "displayName": "Bad", "minKgf": -10, "maxKgf": 120, "source": "x", "note": "x" } ] }
            """;

        Assert.Throws<ArgumentException>(() => TensionTargetPresetCatalog.Parse(json));
    }

    [Fact]
    public void Parse_MissingRequiredField_Throws()
    {
        const string json = """
            { "presets": [ { "displayName": "No id", "minKgf": 90, "maxKgf": 120, "source": "x", "note": "x" } ] }
            """;

        Assert.Throws<JsonException>(() => TensionTargetPresetCatalog.Parse(json));
    }

    [Fact]
    public void Parse_TheShippedTensionTargetsFile_ParsesWithFivePresets()
    {
        string path = FindShippedDataFile();
        string json = File.ReadAllText(path);

        var presets = TensionTargetPresetCatalog.Parse(json);

        Assert.Equal(5, presets.Count);
        Assert.All(presets, p => Assert.Contains("manufacturer", p.Note, StringComparison.OrdinalIgnoreCase));

        var carbon = presets.Single(p => p.Id == "carbon-clincher");
        Assert.Null(carbon.MinKgf);
        Assert.Null(carbon.MaxKgf);
        Assert.Null(carbon.SourceUrl);

        // Presets citing a manufacturer must link to that manufacturer's own domain.
        var rimBrakeAlloy = presets.Single(p => p.Id == "rim-brake-alloy");
        Assert.NotNull(rimBrakeAlloy.MinKgf);
        Assert.NotNull(rimBrakeAlloy.SourceUrl);
        Assert.Contains("mavic.com", rimBrakeAlloy.SourceUrl, StringComparison.OrdinalIgnoreCase);

        var discAlloy = presets.Single(p => p.Id == "disc-alloy");
        Assert.NotNull(discAlloy.MinKgf);
        Assert.NotNull(discAlloy.SourceUrl);
        Assert.Contains("velocityusa.com", discAlloy.SourceUrl, StringComparison.OrdinalIgnoreCase);

        // No primary manufacturer source exists for the track preset - it must say so, not link to one.
        var track = presets.Single(p => p.Id == "track");
        Assert.NotNull(track.MinKgf);
        Assert.Null(track.SourceUrl);
        Assert.Contains("no primary manufacturer source", track.Source, StringComparison.OrdinalIgnoreCase);

        // Loaded touring is built toward the top of the range, not the middle - same "no primary
        // source" honesty as track, plus the window itself must actually sit near the top of a
        // typical alloy rim's safe range rather than centred in it.
        var touring = presets.Single(p => p.Id == "touring-36h-rear");
        Assert.Equal(110, touring.MinKgf);
        Assert.Equal(120, touring.MaxKgf);
        Assert.Null(touring.SourceUrl);
        Assert.Contains("no primary manufacturer source", touring.Source, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("top of", touring.Note, StringComparison.OrdinalIgnoreCase);
    }

    private static string FindShippedDataFile()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Knurl.sln")))
        {
            dir = dir.Parent;
        }

        if (dir is null)
            throw new InvalidOperationException("Couldn't locate the repo root (Knurl.sln) from the test output directory.");

        return Path.Combine(dir.FullName, "src", "Knurl.SpokeTension", "wwwroot", "data", "tension-targets.json");
    }
}
