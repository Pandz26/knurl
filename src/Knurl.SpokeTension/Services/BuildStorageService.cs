using System.Text.Json;
using System.Text.Json.Serialization;
using Knurl.SpokeTension.Core.Domain;
using Microsoft.JSInterop;

namespace Knurl.SpokeTension.Services;

/// <summary>
/// Saves and loads named builds to the browser's localStorage (all builds under one key, keyed
/// by name), plus JSON export/import of a single build. No cookies, no analytics, no telemetry -
/// everything here stays on the device.
/// </summary>
public sealed class BuildStorageService(IJSRuntime js)
{
    private const string StorageKey = "knurl-spoketension-builds";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task<IReadOnlyList<string>> ListBuildNamesAsync()
    {
        var builds = await LoadAllAsync();
        return builds.Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task SaveAsync(SpokeBuild build)
    {
        if (string.IsNullOrWhiteSpace(build.Name))
            throw new ArgumentException("A build needs a name before it can be saved.", nameof(build));

        var builds = await LoadAllAsync();
        builds[build.Name] = build;
        await PersistAsync(builds);
    }

    public async Task<SpokeBuild?> LoadAsync(string name)
    {
        var builds = await LoadAllAsync();
        return builds.TryGetValue(name, out var build) ? build : null;
    }

    public async Task DeleteAsync(string name)
    {
        var builds = await LoadAllAsync();
        if (builds.Remove(name))
        {
            await PersistAsync(builds);
        }
    }

    public static string ExportJson(SpokeBuild build) => JsonSerializer.Serialize(build, JsonOptions);

    public static SpokeBuild? ImportJson(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<SpokeBuild>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<Dictionary<string, SpokeBuild>> LoadAllAsync()
    {
        string? raw = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (string.IsNullOrWhiteSpace(raw)) return new Dictionary<string, SpokeBuild>(StringComparer.OrdinalIgnoreCase);

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, SpokeBuild>>(raw, JsonOptions)
                ?? new Dictionary<string, SpokeBuild>(StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return new Dictionary<string, SpokeBuild>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private async Task PersistAsync(Dictionary<string, SpokeBuild> builds)
    {
        string json = JsonSerializer.Serialize(builds, JsonOptions);
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }
}
