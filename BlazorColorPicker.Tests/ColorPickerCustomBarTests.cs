using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorColorPicker.Tests;

public class ColorPickerCustomBarTests : TestContext
{
    private const int TestTimeout = 3000;
    private const string Toggle = ".color-picker-bar-toggle";
    private const string Bar = ".color-picker-custom-bar";
    private const string Slot = ".color-picker-custom-slot";
    private const string Cell = ".color-picker-case";

    private readonly IColorPickerService _service;
    private readonly IRenderedComponent<ColorPicker> _cut;

    public ColorPickerCustomBarTests()
    {
        Services.AddColorPicker();
        _service = Services.GetRequiredService<IColorPickerService>();
        _cut = RenderComponent<ColorPicker>();
    }

    /// <summary>Opens the picker without waiting for it to close.</summary>
    private Task<ColorPickerResult> Open(ColorPickerParameters parameters)
    {
        Task<ColorPickerResult> result = null!;
        _cut.InvokeAsync(() => { result = _service.ShowColorPickerResult(parameters); }).GetAwaiter().GetResult();
        return result;
    }

    private static ColorPickerParameters WithBar(IReadOnlyList<string?>? colors = null, Action<IReadOnlyList<string?>>? changed = null) => new()
    {
        ColorSelected = "#2196F3",
        ShowCustomColorBar = true,
        CustomColorBarExpanded = true,
        CustomColors = colors,
        OnCustomColorsChanged = changed,
    };

    private static string ColorOf(AngleSharp.Dom.IElement cell) =>
        cell.GetAttribute("style")!.Replace("background-color:", string.Empty).Trim();

    [Fact(Timeout = TestTimeout)]
    public async Task ByDefault_NoToggleAndNoBar()
    {
        _ = Open(new ColorPickerParameters { ColorSelected = "#2196F3" });

        Assert.Empty(_cut.FindAll(Toggle));
        Assert.Empty(_cut.FindAll(Bar));
        Assert.Empty(_cut.FindAll(".color-picker-adjust"));
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task CustomPalette_NeverShowsTheBar()
    {
        _ = Open(WithBar() with { MyColorPallet = ["#FF0000", "#00FF00"] });

        Assert.Empty(_cut.FindAll(Toggle));
        Assert.Empty(_cut.FindAll(Bar));
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task Toggle_ShowsAndHidesTheBar()
    {
        _ = Open(WithBar() with { CustomColorBarExpanded = false });
        Assert.Empty(_cut.FindAll(Bar));
        Assert.Equal("false", _cut.Find(Toggle).GetAttribute("aria-expanded"));

        _cut.Find(Toggle).Click();
        Assert.Single(_cut.FindAll(Bar));
        Assert.Equal(19, _cut.FindAll(Slot).Count);
        Assert.Equal("true", _cut.Find(Toggle).GetAttribute("aria-expanded"));

        _cut.Find(Toggle).Click();
        Assert.Empty(_cut.FindAll(Bar));
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task FilledSlot_Click_ReturnsItsColor_AndCloses()
    {
        var result = Open(WithBar(["#F44336"]));

        _cut.FindAll(Slot)[0].Click();

        var value = await result;
        Assert.Equal("#F44336", value.Hex);
        Assert.Equal("#F44336", value.CustomColors![0]);
        Assert.Empty(_cut.FindAll(".color-picker-modal"));
    }

    [Fact(Timeout = TestTimeout)]
    public async Task Picking_PaletteClick_FillsTheSlot_AndKeepsThePaletteOpen()
    {
        IReadOnlyList<string?>? stored = null;
        var result = Open(WithBar(changed: list => stored = list));

        _cut.FindAll(Slot)[2].Click();
        Assert.Contains("color-picker-picking", _cut.Find(".color-picker-adjust").ClassList);

        var cell = _cut.FindAll(Cell)[0];
        var cellColor = ColorOf(cell);
        cell.Click();

        Assert.False(result.IsCompleted);
        Assert.NotNull(stored);
        Assert.Equal(19, stored!.Count);
        Assert.Equal(cellColor, stored[2]);
        Assert.Contains($"background-color:{cellColor}", _cut.FindAll(Slot)[2].GetAttribute("style"));
        Assert.DoesNotContain("color-picker-picking", _cut.Find(".color-picker-adjust").ClassList);
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task Escape_WhilePicking_LeavesPickingWithoutClosing()
    {
        var result = Open(WithBar());

        _cut.FindAll(Slot)[0].Click();
        _cut.Find(".color-picker-modal").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.False(result.IsCompleted);
        Assert.DoesNotContain("color-picker-picking", _cut.Find(".color-picker-adjust").ClassList);
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task DeleteMode_RemovesTheColor_PaletteClickStillSelects()
    {
        IReadOnlyList<string?>? stored = null;
        var result = Open(WithBar(["#F44336", "#2196F3"], list => stored = list));

        _cut.Find(".color-picker-custom-trash").Click();
        _cut.FindAll(Slot)[0].Click();

        Assert.Null(stored![0]);
        Assert.Equal("#2196F3", stored[1]);

        var cell = _cut.FindAll(Cell)[0];
        var cellColor = ColorOf(cell);
        cell.Click();

        var value = await result;
        Assert.Equal(cellColor, value.Hex, ignoreCase: true);
        Assert.Null(value.CustomColors![0]);
    }

    [Fact(Timeout = TestTimeout)]
    public async Task Cancel_ReturnsTheChangedCustomColors()
    {
        var result = Open(WithBar(["#F44336"]));

        _cut.Find(".color-picker-custom-trash").Click();
        _cut.FindAll(Slot)[0].Click();
        _cut.Find(".color-picker-modal").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        var value = await result;
        Assert.Equal("#2196F3", value.Hex);
        Assert.All(value.CustomColors!, Assert.Null);
    }

    [Fact(Timeout = TestTimeout)]
    public async Task WithoutTheBar_ResultHasNoCustomColors()
    {
        var result = Open(new ColorPickerParameters { ColorSelected = "#2196F3" });

        _cut.FindAll(Cell)[0].Click();

        Assert.Null((await result).CustomColors);
    }

    [Fact(Timeout = TestTimeout)]
    public async Task WithSliders_ToggleAndBarSitInTheAdjustGrid()
    {
        _ = Open(WithBar() with { ShowIntensitySlider = true, ShowHueSlider = true });

        Assert.Contains("color-picker-adjust-with-intensity", _cut.Find(".color-picker-adjust").ClassList);
        Assert.Single(_cut.FindAll(Toggle));
        Assert.Single(_cut.FindAll(Bar));
        await Task.CompletedTask;
    }

    [Fact(Timeout = TestTimeout)]
    public async Task WithoutSliders_UsesTheToggleLayout()
    {
        _ = Open(WithBar());

        Assert.Contains("color-picker-adjust-with-toggle", _cut.Find(".color-picker-adjust").ClassList);
        Assert.Empty(_cut.FindAll(".color-picker-slider"));
        await Task.CompletedTask;
    }
}
