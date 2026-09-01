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
              "source": "Wheelbuilding convention (rule of thumb) — not a manufacturer specification.",
              "note": "Always defer to the rim manufacturer's stated maximum tension."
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
        Assert.Contains("rule of thumb", preset.Source);
        Assert.Contains("manufacturer", preset.Note);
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
    public void Parse_TheShippedTensionTargetsFile_ParsesWithFourPresets()
    {
        string path = FindShippedDataFile();
        string json = File.ReadAllText(path);

        var presets = TensionTargetPresetCatalog.Parse(json);

        Assert.Equal(4, presets.Count);
        Assert.Contains(presets, p => p.Id == "rim-brake-alloy");
        Assert.Contains(presets, p => p.Id == "disc-alloy");
        Assert.Contains(presets, p => p.Id == "carbon-clincher");
        Assert.Contains(presets, p => p.Id == "track");
        Assert.All(presets, p => Assert.Contains("manufacturer", p.Note, StringComparison.OrdinalIgnoreCase));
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
