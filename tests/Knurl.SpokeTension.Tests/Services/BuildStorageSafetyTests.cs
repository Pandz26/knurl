using Bunit;
using Knurl.SpokeTension.Core.Domain;
using Knurl.SpokeTension.Services;

namespace Knurl.SpokeTension.Tests.Services;

/// <summary>Saved builds must never be silently lost: unreadable data is kept, never overwritten.</summary>
public class BuildStorageSafetyTests : BunitContext
{
    private BuildStorageService ServiceWithStoredJson(string? stored)
    {
        JSInterop.Setup<string?>("localStorage.getItem", _ => true).SetResult(stored);
        JSInterop.SetupVoid("localStorage.setItem", _ => true).SetVoidResult();
        return new BuildStorageService(JSInterop.JSRuntime);
    }

    private IReadOnlyList<(string Key, string Value)> SetItemCalls() => JSInterop.Invocations
        .Where(i => i.Identifier == "localStorage.setItem")
        .Select(i => ((string)i.Arguments[0]!, (string)i.Arguments[1]!))
        .ToList();

    [Fact]
    public async Task OneUnreadableBuild_IsKeptOnSave_AndReported()
    {
        const string stored = """
            {
              "Good": { "Name": "Good", "SpokeCount": 32 },
              "Bad": { "Name": "Bad", "SpokeCount": "not a number" }
            }
            """;
        var storage = ServiceWithStoredJson(stored);

        var names = await storage.ListBuildNamesAsync();
        Assert.Equal(["Good"], names);
        Assert.Contains("\"Bad\"", storage.LastLoadProblem);

        await storage.SaveAsync(new SpokeBuild { Name = "New" });

        var (key, value) = Assert.Single(SetItemCalls());
        Assert.Equal(BuildStorageService.StorageKey, key);
        Assert.Contains("\"Good\"", value);
        Assert.Contains("\"New\"", value);
        Assert.Contains("not a number", value); // the unreadable build, untouched
    }

    [Fact]
    public async Task WhollyCorruptStore_IsBackedUpBeforeAnythingIsWritten()
    {
        var storage = ServiceWithStoredJson("{ this is not json");

        await storage.SaveAsync(new SpokeBuild { Name = "New" });

        var calls = SetItemCalls();
        Assert.Equal(2, calls.Count);
        Assert.StartsWith($"{BuildStorageService.StorageKey}-backup-", calls[0].Key);
        Assert.Equal("{ this is not json", calls[0].Value);
        Assert.Equal(BuildStorageService.StorageKey, calls[1].Key);
        Assert.NotNull(storage.LastLoadProblem);
    }

    [Fact]
    public async Task SavedBuild_RoundTripsItsMode()
    {
        var storage = ServiceWithStoredJson(null);
        await storage.SaveAsync(new SpokeBuild { Name = "Simple one", Mode = BuildMode.Simple });

        string savedJson = SetItemCalls().Single().Value;
        Assert.Contains("\"Mode\": \"Simple\"", savedJson);
    }

    [Fact]
    public void Import_BuildWithoutAMode_OpensInAdvanced_SoOldBuildsKeepTheirChecks()
    {
        var build = BuildStorageService.ImportJson("""{ "Name": "Old" }""");

        Assert.NotNull(build);
        Assert.Equal(BuildMode.Advanced, build.Mode);
    }

    [Theory]
    [InlineData("""{ "Name": "x", "CorrectionEfficiency": 0 }""")]
    [InlineData("""{ "Name": "x", "ThreadPitchTpi": -1 }""")]
    [InlineData("""{ "Name": "x", "RightTargetWindow": { "MinKgf": 120, "MaxKgf": 90 } }""")]
    public void Import_SettingsThatWouldBreakTheCalculator_AreRejected(string json)
    {
        Assert.Null(BuildStorageService.ImportJson(json));
    }
}
