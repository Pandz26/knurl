using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Knurl.SpokeTension.Core.Domain;
using Microsoft.JSInterop;

namespace Knurl.SpokeTension.Services;

/// <summary>
/// Saves and loads named builds to the browser's localStorage (all builds under one key, keyed
/// by name), plus JSON export/import of a single build. No cookies, no analytics, no telemetry -
/// everything here stays on the device.
/// <para>
/// Never throws away data it can't read. A saved build that won't parse (or holds settings that
/// would break the calculator) is kept exactly as stored and written back untouched on every save;
/// if the whole store won't parse, it's copied to a backup key before anything new is written.
/// <see cref="LastLoadProblem"/> says, in plain language, when either has happened.
/// </para>
/// </summary>
public sealed class BuildStorageService(IJSRuntime js)
{
    public const string StorageKey = "knurl-spoketension-builds";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>A plain-language description of what couldn't be read on the most recent load, or
    /// null when everything loaded.</summary>
    public string? LastLoadProblem { get; private set; }

    public async Task<IReadOnlyList<string>> ListBuildNamesAsync()
    {
        var stored = await LoadAllAsync();
        return stored.Builds.Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task SaveAsync(SpokeBuild build)
    {
        if (string.IsNullOrWhiteSpace(build.Name))
            throw new ArgumentException("A build needs a name before it can be saved.", nameof(build));

        var stored = await LoadAllAsync();
        stored.Builds[build.Name] = build;
        stored.Unreadable.Remove(build.Name); // the user chose to replace it
        await PersistAsync(stored);
    }

    public async Task<SpokeBuild?> LoadAsync(string name)
    {
        var stored = await LoadAllAsync();
        return stored.Builds.TryGetValue(name, out var build) ? build : null;
    }

    public async Task DeleteAsync(string name)
    {
        var stored = await LoadAllAsync();
        if (stored.Builds.Remove(name))
        {
            await PersistAsync(stored);
        }
    }

    public static string ExportJson(SpokeBuild build) => JsonSerializer.Serialize(build, JsonOptions);

    /// <summary>Reads one exported build. Null when the file isn't a build, or holds settings that
    /// would break the calculator (see <see cref="Validate"/>).</summary>
    public static SpokeBuild? ImportJson(string json)
    {
        try
        {
            if (JsonNode.Parse(json) is not JsonObject node) return null;
            return ReadBuild(node);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>
    /// Settings the calculator divides by or compares against, and that a hand-edited or damaged
    /// file could set to something meaningless. Returns why the build is unusable, or null if it's
    /// fine.
    /// </summary>
    public static string? Validate(SpokeBuild build)
    {
        if (!(build.CorrectionEfficiency > 0)) return "correction efficiency must be above zero";
        if (!(build.ThreadPitchTpi > 0)) return "thread pitch must be above zero";
        if (!(build.SuggestedTurnStep > 0)) return "suggested turn step must be above zero";
        if (!(build.SlackThresholdFraction >= 0)) return "slack threshold can't be negative";
        if (!(build.DishDivergenceThresholdFraction >= 0)) return "dish threshold can't be negative";
        if (!(build.StdDevGoodThresholdFraction >= 0) || !(build.StdDevAcceptableThresholdFraction >= 0)) return "evenness thresholds can't be negative";
        foreach (var window in new[] { build.LeftTargetWindow, build.RightTargetWindow })
        {
            if (window is not null && !(window.MinKgf < window.MaxKgf)) return "a target tension's minimum must be below its maximum";
        }
        return null;
    }

    private static SpokeBuild? ReadBuild(JsonObject node)
    {
        MigrateLegacyTargetWindow(node);
        var build = node.Deserialize<SpokeBuild>(JsonOptions);
        return build is not null && Validate(build) is null ? build : null;
    }

    /// <summary>
    /// Builds saved before per-side target windows carried one <c>TargetWindow</c> that was applied
    /// to both sides. It was always entered as a drive-side figure, so it moves to the right
    /// (drive/rotor) side and the left side goes back to being derived from it via dish - except on
    /// a symmetric front rim-brake wheel, where both sides genuinely share it.
    /// </summary>
    private static void MigrateLegacyTargetWindow(JsonObject build)
    {
        if (!build.TryGetPropertyValue("TargetWindow", out var legacy)) return;
        build.Remove("TargetWindow");

        if (build.ContainsKey(nameof(SpokeBuild.LeftTargetWindow)) || build.ContainsKey(nameof(SpokeBuild.RightTargetWindow))) return;

        bool symmetric = build[nameof(SpokeBuild.WheelType)] is JsonValue wheelType
            && wheelType.TryGetValue<string>(out var wheelTypeName)
            && wheelTypeName == nameof(WheelType.FrontRimBrake);

        build[nameof(SpokeBuild.RightTargetWindow)] = legacy?.DeepClone();
        if (symmetric)
        {
            build[nameof(SpokeBuild.LeftTargetWindow)] = legacy?.DeepClone();
            build[nameof(SpokeBuild.DerivedTargetWindowSide)] = null;
        }
        else
        {
            build[nameof(SpokeBuild.DerivedTargetWindowSide)] = nameof(WheelSide.Left);
        }
    }

    private async Task<StoredBuilds> LoadAllAsync()
    {
        LastLoadProblem = null;
        var stored = new StoredBuilds();

        string? raw = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        if (string.IsNullOrWhiteSpace(raw)) return stored;

        JsonObject? all = null;
        try
        {
            all = JsonNode.Parse(raw) as JsonObject;
        }
        catch (JsonException)
        {
        }

        if (all is null)
        {
            string backupKey = $"{StorageKey}-backup-{StableHash(raw)}";
            await js.InvokeVoidAsync("localStorage.setItem", backupKey, raw);
            LastLoadProblem = $"Your saved builds couldn't be read. A copy was kept in this browser's storage under \"{backupKey}\" so nothing is lost.";
            return stored;
        }

        foreach (var (name, node) in all)
        {
            SpokeBuild? build = null;
            if (node is JsonObject buildObject)
            {
                var copy = (JsonObject)buildObject.DeepClone();
                try
                {
                    build = ReadBuild(copy);
                }
                catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException)
                {
                }
            }

            if (build is not null) stored.Builds[name] = build;
            else stored.Unreadable[name] = node?.DeepClone();
        }

        if (stored.Unreadable.Count > 0)
        {
            string names = string.Join(", ", stored.Unreadable.Keys.Select(n => $"\"{n}\""));
            LastLoadProblem = $"{stored.Unreadable.Count} saved build(s) couldn't be read ({names}). They've been left exactly as they were.";
        }

        return stored;
    }

    private async Task PersistAsync(StoredBuilds stored)
    {
        var output = JsonSerializer.SerializeToNode(stored.Builds, JsonOptions) as JsonObject ?? new JsonObject();
        foreach (var (name, node) in stored.Unreadable)
        {
            if (!output.ContainsKey(name)) output[name] = node?.DeepClone();
        }

        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, output.ToJsonString(JsonOptions));
    }

    /// <summary>FNV-1a, so the same unreadable content always maps to the same backup key instead
    /// of piling up a new copy on every page load.</summary>
    private static string StableHash(string text)
    {
        uint hash = 2166136261;
        foreach (char c in text)
        {
            hash ^= c;
            hash *= 16777619;
        }
        return hash.ToString("x8");
    }

    private sealed class StoredBuilds
    {
        public Dictionary<string, SpokeBuild> Builds { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, JsonNode?> Unreadable { get; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
