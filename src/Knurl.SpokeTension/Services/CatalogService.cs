using Knurl.SpokeTension.Core.Presets;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Services;

/// <summary>Loads the spoke-profile and tension-target-preset data files shipped in wwwroot/data.</summary>
public sealed class CatalogService(HttpClient http)
{
    public async Task<IReadOnlyList<SpokeProfile>> LoadSpokeProfilesAsync()
    {
        string json = await http.GetStringAsync("data/spoke-profiles.json");
        return SpokeProfileCatalog.Parse(json);
    }

    public async Task<IReadOnlyList<TensionTargetPreset>> LoadTensionTargetPresetsAsync()
    {
        string json = await http.GetStringAsync("data/tension-targets.json");
        return TensionTargetPresetCatalog.Parse(json);
    }
}
