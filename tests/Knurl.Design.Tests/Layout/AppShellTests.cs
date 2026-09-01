using Bunit;
using Knurl.Design.Layout;
using Microsoft.AspNetCore.Components;

namespace Knurl.Design.Tests.Layout;

public class AppShellTests : BunitContext
{
    public AppShellTests()
    {
        // AppShell resolves its theme via a JS-isolated module import in OnAfterRenderAsync;
        // bUnit runs no real browser, so that call must be stubbed or rendering throws.
        var module = JSInterop.SetupModule("./_content/Knurl.Design/js/theme.js");
        module.Setup<string>("initTheme").SetResult("dark");
    }

    [Fact]
    public void RendersChildContentAndTitle_WithoutThrowing()
    {
        RenderFragment content = builder =>
        {
            builder.OpenElement(0, "p");
            builder.AddContent(1, "shell smoke test content");
            builder.CloseElement();
        };

        var cut = Render<AppShell>(parameters => parameters
            .Add(p => p.Title, "Example Tool")
            .Add(p => p.ChildContent, content));

        Assert.Contains("knurl", cut.Markup);
        Assert.Contains("Example Tool", cut.Markup);
        Assert.Contains("shell smoke test content", cut.Markup);
    }

    [Fact]
    public void RendersWithoutTitle_WithoutThrowing()
    {
        var cut = Render<AppShell>();

        Assert.Contains("knurl", cut.Markup);
    }
}
