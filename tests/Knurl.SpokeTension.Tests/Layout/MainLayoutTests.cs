using System.Net;
using Bunit;
using Knurl.SpokeTension.Layout;
using Knurl.SpokeTension.Pages;
using Knurl.SpokeTension.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Knurl.SpokeTension.Tests.Layout;

/// <summary>
/// MainLayout is what the Blazor Router actually instantiates as DefaultLayout, wrapping
/// AppShell (from Knurl.Design) around whatever page is routed. A parameter-shape mismatch
/// between them (e.g. AppShell expecting Body instead of ChildContent) only throws at
/// SetParametersAsync time - it compiles fine and only fails when something actually renders.
/// These tests render that exact composition so that failure shows up here, not as a blank
/// page in the browser.
/// </summary>
public class MainLayoutTests : BunitContext
{
    public MainLayoutTests()
    {
        var module = JSInterop.SetupModule("./_content/Knurl.Design/js/theme.js");
        module.Setup<string>("initTheme").SetResult("dark");

        // Home's OnInitializedAsync does real async work (HTTP fetch of the data files,
        // localStorage read for saved builds) - stub both so rendering it here exercises the
        // same startup path the browser does, rather than skipping it.
        JSInterop.Setup<string?>("localStorage.getItem", _ => true).SetResult((string?)null);
        JSInterop.SetupVoid("localStorage.setItem", _ => true).SetVoidResult();

        Services.AddScoped(_ => new HttpClient(new EmptyCatalogHandler()) { BaseAddress = new Uri("http://localhost/") });
        Services.AddScoped<CatalogService>();
        Services.AddScoped<BuildStorageService>();
    }

    [Fact]
    public void RendersBodyContent_WithoutThrowing()
    {
        RenderFragment body = builder =>
        {
            builder.OpenElement(0, "p");
            builder.AddContent(1, "layout smoke test content");
            builder.CloseElement();
        };

        var cut = Render<MainLayout>(parameters => parameters.Add(p => p.Body, body));

        Assert.Contains("knurl", cut.Markup);
        Assert.Contains("Spoke Tension", cut.Markup);
        Assert.Contains("layout smoke test content", cut.Markup);
    }

    [Fact]
    public void RendersHomePageInsideLayout_WithoutThrowing()
    {
        RenderFragment homePage = builder =>
        {
            builder.OpenComponent<Home>(0);
            builder.CloseComponent();
        };

        var cut = Render<MainLayout>(parameters => parameters.Add(p => p.Body, homePage));

        Assert.Contains("Spoke Tension", cut.Markup);
        Assert.Contains("What does your meter show?", cut.Markup);
    }

    [Fact]
    public void RendersDesignPreviewPageInsideLayout_WithoutThrowing()
    {
        RenderFragment previewPage = builder =>
        {
            builder.OpenComponent<DesignPreview>(0);
            builder.CloseComponent();
        };

        var cut = Render<MainLayout>(parameters => parameters.Add(p => p.Body, previewPage));

        Assert.Contains("Knurl.Design component preview", cut.Markup);
    }

    /// <summary>Returns an empty profiles/presets catalog for any request - enough for Home's
    /// startup to complete without throwing, without asserting anything about data content.</summary>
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
