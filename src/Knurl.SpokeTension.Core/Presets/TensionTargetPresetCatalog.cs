using System.Text.Json;
using System.Text.Json.Serialization;

namespace Knurl.SpokeTension.Core.Presets;

/// <summary>Parses the tension-targets JSON file shipped with the app into validated presets.</summary>
public static class TensionTargetPresetCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static IReadOnlyList<TensionTargetPreset> Parse(string json)
    {
        var file = JsonSerializer.Deserialize<TensionTargetPresetFile>(json, JsonOptions)
            ?? throw new InvalidDataException("Tension target preset file is empty or invalid.");

        foreach (var preset in file.Presets)
        {
            if (preset.MinKgf <= 0 || preset.MaxKgf <= 0)
                throw new ArgumentException($"Preset '{preset.Id}' must have positive kgf values.");
            if (preset.MinKgf >= preset.MaxKgf)
                throw new ArgumentException($"Preset '{preset.Id}' must have MinKgf < MaxKgf.");
        }

        return file.Presets;
    }

    private sealed record TensionTargetPresetFile(
        [property: JsonPropertyName("presets")] IReadOnlyList<TensionTargetPreset> Presets);
}
