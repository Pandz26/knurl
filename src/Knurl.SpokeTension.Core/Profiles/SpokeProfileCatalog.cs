using System.Text.Json;
using System.Text.Json.Serialization;
using Knurl.SpokeTension.Core.Conversion;

namespace Knurl.SpokeTension.Core.Profiles;

/// <summary>Parses the spoke-profiles JSON file shipped with the app into validated <see cref="SpokeProfile"/> records.</summary>
public static class SpokeProfileCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>Parses and validates every profile in the given JSON document. Throws if the JSON is malformed
    /// or any profile's calibration points are not strictly ascending in reading and monotonic in kgf.</summary>
    public static IReadOnlyList<SpokeProfile> Parse(string json)
    {
        var file = JsonSerializer.Deserialize<SpokeProfileFile>(json, JsonOptions)
            ?? throw new InvalidDataException("Spoke profile file is empty or invalid.");

        foreach (var profile in file.Profiles)
        {
            TensionConverter.EnsureValidCalibration(profile.CalibrationPoints);
        }

        return file.Profiles;
    }

    private sealed record SpokeProfileFile(
        [property: JsonPropertyName("profiles")] IReadOnlyList<SpokeProfile> Profiles);
}
