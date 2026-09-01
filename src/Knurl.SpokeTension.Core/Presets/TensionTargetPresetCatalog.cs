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
            bool hasMin = preset.MinKgf.HasValue;
            bool hasMax = preset.MaxKgf.HasValue;

            if (hasMin != hasMax)
                throw new ArgumentException($"Preset '{preset.Id}' must set both MinKgf and MaxKgf, or neither (a stub preset with no figures).");

            if (hasMin)
            {
                if (preset.MinKgf!.Value <= 0 || preset.MaxKgf!.Value <= 0)
                    throw new ArgumentException($"Preset '{preset.Id}' must have positive kgf values.");
                if (preset.MinKgf.Value >= preset.MaxKgf.Value)
                    throw new ArgumentException($"Preset '{preset.Id}' must have MinKgf < MaxKgf.");
            }
        }

        return file.Presets;
    }

    private sealed record TensionTargetPresetFile(
        [property: JsonPropertyName("presets")] IReadOnlyList<TensionTargetPreset> Presets);
}
