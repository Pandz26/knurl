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
              "comment": "Placeholder — replace with your meter's chart.",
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
        Assert.Equal("Placeholder — replace with your meter's chart.", profile.Comment);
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
}
