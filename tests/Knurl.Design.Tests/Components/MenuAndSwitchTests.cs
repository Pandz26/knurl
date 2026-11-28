using Bunit;
using Knurl.Design.Components;
using Microsoft.AspNetCore.Components;

namespace Knurl.Design.Tests.Components;

public class MenuAndSwitchTests : BunitContext
{
    private IRenderedComponent<Menu> RenderMenu(Action onFirst, Action onSecond) => Render<Menu>(p => p
        .Add(m => m.Label, "Build")
        .Add(m => m.ChildContent, (RenderFragment)(builder =>
        {
            builder.OpenComponent<MenuItem>(0);
            builder.AddAttribute(1, nameof(MenuItem.OnClick), EventCallback.Factory.Create(this, onFirst));
            builder.AddAttribute(2, nameof(MenuItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "First")));
            builder.CloseComponent();
            builder.OpenComponent<MenuItem>(3);
            builder.AddAttribute(4, nameof(MenuItem.OnClick), EventCallback.Factory.Create(this, onSecond));
            builder.AddAttribute(5, nameof(MenuItem.CloseOnClick), false);
            builder.AddAttribute(6, nameof(MenuItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Second")));
            builder.CloseComponent();
        })));

    [Fact]
    public void Menu_IsClosedUntilItsButtonIsClicked()
    {
        var cut = RenderMenu(() => { }, () => { });

        Assert.Empty(cut.FindAll("[role=menuitem]"));
        Assert.Equal("false", cut.Find(".knurl-menu__trigger").GetAttribute("aria-expanded"));

        cut.Find(".knurl-menu__trigger").Click();

        Assert.Equal(2, cut.FindAll("[role=menuitem]").Count);
        Assert.Equal("true", cut.Find(".knurl-menu__trigger").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void ChoosingAnItem_RunsItAndClosesTheMenu()
    {
        bool ran = false;
        var cut = RenderMenu(() => ran = true, () => { });

        cut.Find(".knurl-menu__trigger").Click();
        cut.FindAll("[role=menuitem]")[0].Click();

        Assert.True(ran);
        Assert.Empty(cut.FindAll("[role=menuitem]"));
    }

    [Fact]
    public void AnItemCanKeepTheMenuOpen()
    {
        bool ran = false;
        var cut = RenderMenu(() => { }, () => ran = true);

        cut.Find(".knurl-menu__trigger").Click();
        cut.FindAll("[role=menuitem]")[1].Click();

        Assert.True(ran);
        Assert.Equal(2, cut.FindAll("[role=menuitem]").Count);
    }

    [Fact]
    public void Escape_ClosesTheMenu()
    {
        var cut = RenderMenu(() => { }, () => { });

        cut.Find(".knurl-menu__trigger").Click();
        cut.Find("[role=menu]").KeyDown("Escape");

        Assert.Empty(cut.FindAll("[role=menuitem]"));
    }

    [Fact]
    public void Switch_IsAnAccessibleCheckbox_AndReportsChanges()
    {
        bool? reported = null;
        var cut = Render<Switch>(p => p
            .Add(s => s.Label, "Advanced options")
            .Add(s => s.Checked, false)
            .Add(s => s.CheckedChanged, v => reported = v));

        var input = cut.Find("input[type=checkbox][role=switch]");
        input.Change(true);

        Assert.True(reported);
        Assert.Contains("Advanced options", cut.Markup);
    }
}
