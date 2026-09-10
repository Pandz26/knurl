using System.Text.Json;
using Knurl.SpokeTension.Core.Profiles;

namespace Knurl.SpokeTension.Core.Tests.Profiles;

public class SpokeProfileCatalogTests
{
    private const string ValidJson = """
        {
          "profiles": [
            {
              "id": "round-2.0",
              "displayName": "Round 2.0mm",
              "description": "Round 2.0mm plain-gauge spoke",
              "unverified": true,
              "comment": "Placeholder - replace with your meter's chart.",
              "calibrationPoints": [
                { "reading": 10, "kgf": 50 },
                { "reading": 20, "kgf": 100 }
              ]
            }
          ]
        }
        """;

    [Fact]
    public void Parse_ValidJson_ReturnsProfileWithAllFields()
    {
        var profiles = SpokeProfileCatalog.Parse(ValidJson);

        var profile = Assert.Single(profiles);
        Assert.Equal("round-2.0", profile.Id);
        Assert.Equal("Round 2.0mm", profile.DisplayName);
        Assert.Equal("Round 2.0mm plain-gauge spoke", profile.Description);
        Assert.True(profile.Unverified);
        Assert.Equal("Placeholder - replace with your meter's chart.", profile.Comment);
        Assert.Equal(2, profile.CalibrationPoints.Count);
        Assert.Equal(10, profile.CalibrationPoints[0].Reading);
        Assert.Equal(50, profile.CalibrationPoints[0].Kgf);
    }

    [Fact]
    public void Parse_NonMonotonicCalibrationPoints_Throws()
    {
        const string json = """
            {
              "profiles": [
                {
                  "id": "bad",
                  "displayName": "Bad",
                  "description": "Bad profile",
                  "calibrationPoints": [
                    { "reading": 10, "kgf": 50 },
                    { "reading": 20, "kgf": 40 },
                    { "reading": 30, "kgf": 100 }
                  ]
                }
              ]
            }
            """;

        Assert.Throws<ArgumentException>(() => SpokeProfileCatalog.Parse(json));
    }

    [Fact]
    public void Parse_MissingRequiredField_Throws()
    {
        const string json = """
            {
              "profiles": [
                {
                  "displayName": "No id",
                  "description": "Missing id field",
                  "calibrationPoints": [
                    { "reading": 10, "kgf": 50 },
                    { "reading": 20, "kgf": 100 }
                  ]
                }
              ]
            }
            """;

        Assert.Throws<JsonException>(() => SpokeProfileCatalog.Parse(json));
    }

    [Fact]
    public void Parse_EmptyDocument_Throws()
    {
        Assert.ThrowsAny<Exception>(() => SpokeProfileCatalog.Parse("null"));
    }

    [Fact]
    public void Parse_TheShippedSpokeProfilesFile_HasSixVerifiedToopreProfilesAndOnePlaceholder()
    {
        string json = File.ReadAllText(FindShippedDataFile());
        var profiles = SpokeProfileCatalog.Parse(json);

        Assert.Equal(7, profiles.Count);

        var toopreProfiles = profiles.Where(p => p.Meter == "TOOPRE TL-P03").ToList();
        Assert.Equal(6, toopreProfiles.Count);
        Assert.All(toopreProfiles, p => Assert.False(p.Unverified));
        Assert.All(toopreProfiles, p => Assert.Equal("TOOPRE TL-P03 printed conversion card (Convertible Table)", p.Source));

        var placeholder = profiles.Single(p => p.Unverified);
        Assert.Equal("bladed-0.9x2.0", placeholder.Id);
        Assert.Null(placeholder.Meter);
    }

    // Endpoints below are transcribed directly from the TOOPRE TL-P03's printed conversion card
    // (the "Convertible Table"). A blank cell in that card means the reading is outside what's
    // measurable for that gauge, so each profile's table must start and end exactly where the
    // printed column does - never extrapolated or filled in.
    [Theory]
    [InlineData("toopre-tlp03-round-1.5", 15, 46, 26, 156)]
    [InlineData("toopre-tlp03-round-1.6", 16, 45, 27, 157)]
    [InlineData("toopre-tlp03-round-1.7", 17, 46, 28, 169)]
    [InlineData("toopre-tlp03-round-1.8", 19, 48, 29, 160)]
    [InlineData("toopre-tlp03-round-2.0", 22, 49, 31, 160)]
    [InlineData("toopre-tlp03-round-2.3", 27, 42, 35, 157)]
    public void ToopreProfile_TableIsStrictlyIncreasing_AndEndpointsMatchThePrintedCard(
        string id, double firstReading, double firstKgf, double lastReading, double lastKgf)
    {
        string json = File.ReadAllText(FindShippedDataFile());
        var profile = SpokeProfileCatalog.Parse(json).Single(p => p.Id == id);

        Assert.Equal(firstReading, profile.CalibrationPoints[0].Reading);
        Assert.Equal(firstKgf, profile.CalibrationPoints[0].Kgf);
        Assert.Equal(lastReading, profile.CalibrationPoints[^1].Reading);
        Assert.Equal(lastKgf, profile.CalibrationPoints[^1].Kgf);

        for (int i = 1; i < profile.CalibrationPoints.Count; i++)
        {
            Assert.True(profile.CalibrationPoints[i].Reading > profile.CalibrationPoints[i - 1].Reading);
            Assert.True(profile.CalibrationPoints[i].Kgf > profile.CalibrationPoints[i - 1].Kgf);
        }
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

        return Path.Combine(dir.FullName, "src", "Knurl.SpokeTension", "wwwroot", "data", "spoke-profiles.json");
    }
}
