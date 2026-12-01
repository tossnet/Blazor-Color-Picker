using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorColorPicker.Tests;

public class CustomColorBarTests : TestContext
{
    private const string Slot = ".color-picker-custom-slot";
    private const string Trash = ".color-picker-custom-trash";

    private static string?[] Slots(params string?[] colors)
    {
        var slots = new string?[19];
        colors.CopyTo(slots, 0);
        return slots;
    }

    private IRenderedComponent<CustomColorBar> RenderBar(
        string?[] colors,
        int? pickingSlot = null,
        Action<int?>? pickingSlotChanged = null,
        Action<string>? colorSelected = null,
        Action<int>? colorRemoved = null) =>
        RenderComponent<CustomColorBar>(ps => ps
            .Add(p => p.Colors, colors)
            .Add(p => p.PickingSlot, pickingSlot)
            .Add(p => p.PickingSlotChanged, EventCallback.Factory.Create<int?>(this, slot => pickingSlotChanged?.Invoke(slot)))
            .Add(p => p.OnColorSelected, EventCallback.Factory.Create<string>(this, color => colorSelected?.Invoke(color)))
            .Add(p => p.OnColorRemoved, EventCallback.Factory.Create<int>(this, slot => colorRemoved?.Invoke(slot))));

    [Fact]
    public void Renders_OneButtonPerSlot_EmptySlotsAsCheckerboard()
    {
        var cut = RenderBar(Slots("#F44336", null, "#2196F3"));

        var slots = cut.FindAll(Slot);
        Assert.Equal(19, slots.Count);
        Assert.Contains("background-color:#F44336", slots[0].GetAttribute("style"));
        Assert.Contains("color-picker-custom-slot-empty", slots[1].ClassList);
        Assert.Null(slots[0].GetAttribute("aria-pressed"));
        Assert.Equal("false", slots[1].GetAttribute("aria-pressed"));
    }

    [Fact]
    public void FilledSlot_Click_SelectsItsColor()
    {
        string? selected = null;
        var cut = RenderBar(Slots("#F44336"), colorSelected: c => selected = c);

        cut.FindAll(Slot)[0].Click();

        Assert.Equal("#F44336", selected);
    }

    [Fact]
    public void EmptySlot_Click_StartsPicking_SecondClickStopsIt()
    {
        int? picking = -1;
        var cut = RenderBar(Slots("#F44336"), pickingSlotChanged: s => picking = s);

        cut.FindAll(Slot)[3].Click();
        Assert.Equal(3, picking);

        cut.SetParametersAndRender(ps => ps.Add(p => p.PickingSlot, 3));
        var active = cut.FindAll(Slot)[3];
        Assert.Contains("color-picker-custom-slot-active", active.ClassList);
        Assert.Equal("true", active.GetAttribute("aria-pressed"));

        active.Click();
        Assert.Null(picking);
    }

    [Fact]
    public void DeleteMode_RemovesFilledSlots_AndStaysActive()
    {
        var removed = new List<int>();
        string? selected = null;
        var cut = RenderBar(Slots("#F44336", "#2196F3"), colorRemoved: removed.Add, colorSelected: c => selected = c);

        cut.Find(Trash).Click();
        Assert.Equal("true", cut.Find(Trash).GetAttribute("aria-pressed"));

        cut.FindAll(Slot)[0].Click();
        cut.FindAll(Slot)[1].Click();

        Assert.Equal([0, 1], removed);
        Assert.Null(selected);
        Assert.Equal("true", cut.Find(Trash).GetAttribute("aria-pressed"));
    }

    [Fact]
    public void DeleteMode_IsToggledOffByTrash()
    {
        var cut = RenderBar(Slots("#F44336"));

        cut.Find(Trash).Click();
        cut.Find(Trash).Click();

        Assert.Equal("false", cut.Find(Trash).GetAttribute("aria-pressed"));
        Assert.DoesNotContain("color-picker-custom-bar-deleting", cut.Find(".color-picker-custom-bar").ClassList);
    }

    [Fact]
    public void DeleteMode_EmptySlotClick_LeavesDeleteMode_AndStartsPicking()
    {
        int? picking = null;
        var cut = RenderBar(Slots("#F44336"), pickingSlotChanged: s => picking = s);

        cut.Find(Trash).Click();
        cut.FindAll(Slot)[5].Click();

        Assert.Equal(5, picking);
        Assert.Equal("false", cut.Find(Trash).GetAttribute("aria-pressed"));
    }

    [Fact]
    public void Trash_CancelsPicking()
    {
        int? picking = 2;
        var cut = RenderBar(Slots(), pickingSlot: 2, pickingSlotChanged: s => picking = s);

        cut.Find(Trash).Click();

        Assert.Null(picking);
    }
}
