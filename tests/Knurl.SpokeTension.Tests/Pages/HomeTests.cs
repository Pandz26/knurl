using System.Net;
using AngleSharp.Dom;
using Bunit;
using Knurl.SpokeTension.Pages;
using Knurl.SpokeTension.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Knurl.SpokeTension.Tests.Pages;

public class HomeTests : BunitContext
{
    private string? _storedBuilds;

    public HomeTests()
    {
        JSInterop.Setup<string?>("localStorage.getItem", _ => true).SetResult(_storedBuilds);
        JSInterop.SetupVoid("localStorage.setItem", _ => true).SetVoidResult();

        Services.AddScoped(_ => new HttpClient(new EmptyCatalogHandler()) { BaseAddress = new Uri("http://localhost/") });
        Services.AddScoped<CatalogService>();
        Services.AddScoped<BuildStorageService>();
    }

    private IRenderedComponent<Home> RenderHome() => Render<Home>();

    private static IElement AdvancedSwitch(IRenderedComponent<Home> cut) => cut.Find("input[role=switch]");

    [Fact]
    public void StartsInSimpleMode_ShowingOnlyTheEssentials()
    {
        var cut = RenderHome();

        Assert.False(AdvancedSwitch(cut).HasAttribute("checked"));
        Assert.Contains("What does your meter show?", cut.Markup);
        Assert.DoesNotContain("Hub, rim &amp; lacing", cut.Markup);
        Assert.DoesNotContain("Target tension", cut.Markup);
        Assert.DoesNotContain("How even?", cut.Markup);
        Assert.Contains("Simple mode evens out each side", cut.Markup);
    }

    [Fact]
    public void AdvancedOptions_RevealsTheFullControls()
    {
        var cut = RenderHome();

        AdvancedSwitch(cut).Change(true);

        Assert.Contains("Hub, rim &amp; lacing", cut.Markup);
        Assert.Contains("Target tension (target window)", cut.Markup);
        Assert.Contains("How even? (variance tolerance)", cut.Markup);
        Assert.Contains("Gear side (drive)", cut.Markup);
        Assert.DoesNotContain("Simple mode evens out each side", cut.Markup);
    }

    [Fact]
    public void EnteringReadings_GivesPlainStepsInsteadOfACorrectionColumn()
    {
        var cut = RenderHome();
        // Second select is "What does your meter show?" - option 1 is "Tension in kgf".
        cut.FindAll("select")[1].Change("1");

        // 32 spokes => 16 per side; the second table's inputs are the gear side. Re-find each input:
        // every change re-renders the table.
        for (int i = 16; i < 31; i++) cut.FindAll("input.spoke-table__input")[i].Change("100");
        cut.FindAll("input.spoke-table__input")[31].Change("70");

        Assert.DoesNotContain(">Correction<", cut.Markup);
        Assert.Contains("Steps, in order", cut.Markup);
        Assert.Contains("Gear side, spoke 16:", cut.Markup);
        Assert.Contains("tighten to about", cut.Markup);
        Assert.Contains("Which way is tighter?", cut.Markup);
    }

    [Fact]
    public void BuildMenu_HoldsTheFileActions()
    {
        var cut = RenderHome();

        Assert.DoesNotContain("Export to file", cut.Markup);
        cut.Find(".knurl-menu__trigger").Click();

        Assert.Contains("Save…", cut.Markup);
        Assert.Contains("Export to file", cut.Markup);
        Assert.Contains("Import from file…", cut.Markup);
        Assert.Equal("true", cut.Find(".knurl-menu__trigger").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void SavingOverAnotherBuildsName_AsksFirst()
    {
        _storedBuilds = """{ "Rear wheel": { "Name": "Rear wheel" } }""";
        JSInterop.Setup<string?>("localStorage.getItem", _ => true).SetResult(_storedBuilds);
        var cut = RenderHome();

        cut.Find(".knurl-menu__trigger").Click();
        cut.FindAll("[role=menuitem]").First(e => e.TextContent.Contains("Save")).Click();
        cut.Find("input.calculator__text").Input("Rear wheel");
        cut.Find("form.calculator__save").Submit();

        Assert.Contains("There's already a saved build called \"Rear wheel\"", cut.Markup);
        Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "localStorage.setItem");
    }

    private sealed class EmptyCatalogHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string json = request.RequestUri!.AbsolutePath.Contains("spoke-profiles")
                ? """{"profiles":[]}"""
                : """{"presets":[]}""";

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
        }
    }
}
