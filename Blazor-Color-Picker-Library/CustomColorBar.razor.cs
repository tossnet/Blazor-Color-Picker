using Microsoft.AspNetCore.Components;

namespace BlazorColorPicker;

/// <summary>
/// Bar of custom colors under the Material palette.
/// A filled slot selects its color, an empty slot starts picking a palette color into it,
/// and the trash button toggles a delete mode that empties the slots clicked.
/// </summary>
public partial class CustomColorBar
{
    /// <summary>Slots of the bar; null = empty slot.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<string?> Colors { get; set; } = [];

    /// <summary>Empty slot waiting for a palette color, or null.</summary>
    [Parameter] public int? PickingSlot { get; set; }

    [Parameter] public EventCallback<int?> PickingSlotChanged { get; set; }

    /// <summary>A filled slot was clicked (normal mode).</summary>
    [Parameter] public EventCallback<string> OnColorSelected { get; set; }

    /// <summary>A filled slot was clicked in delete mode.</summary>
    [Parameter] public EventCallback<int> OnColorRemoved { get; set; }

    private bool _deleteMode;

    private string BarCssClass => _deleteMode
        ? "color-picker-custom-bar color-picker-custom-bar-deleting"
        : "color-picker-custom-bar";

    private string TrashCssClass => _deleteMode
        ? "color-picker-custom-trash color-picker-custom-trash-active"
        : "color-picker-custom-trash";

    private string SlotCssClass(int index, string? color) => color is not null
        ? "color-picker-custom-slot"
        : PickingSlot == index
            ? "color-picker-custom-slot color-picker-custom-slot-empty color-picker-custom-slot-active"
            : "color-picker-custom-slot color-picker-custom-slot-empty";

    private static string? SlotStyle(string? color) => color is null ? null : $"background-color:{color}";

    private static string SlotLabel(string? color) => color ?? "Empty slot: pick a palette color";

    /// <summary>Only empty slots are toggle buttons (picking on / off).</summary>
    private string? SlotPressed(int index, string? color) => color is not null
        ? null
        : PickingSlot == index ? "true" : "false";

    private async Task SlotClick(int index)
    {
        var color = Colors[index];

        if (color is null)
        {
            _deleteMode = false;
            await SetPickingSlot(PickingSlot == index ? null : index);
        }
        else if (_deleteMode)
        {
            await OnColorRemoved.InvokeAsync(index);
        }
        else
        {
            await OnColorSelected.InvokeAsync(color);
        }
    }

    private async Task ToggleDeleteMode()
    {
        _deleteMode = !_deleteMode;

        if (_deleteMode)
            await SetPickingSlot(null);
    }

    private Task SetPickingSlot(int? slot) => PickingSlot == slot
        ? Task.CompletedTask
        : PickingSlotChanged.InvokeAsync(slot);
}
