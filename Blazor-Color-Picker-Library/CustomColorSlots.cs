namespace BlazorColorPicker;

/// <summary>
/// Fixed-position slots of the custom color bar: one slot per palette column, null = empty slot.
/// Every operation returns a new array, so a list handed to the developer is never modified afterwards.
/// </summary>
internal static class CustomColorSlots
{
    internal const int Count = PaletteColorMath.Columns;

    /// <summary>Pads or truncates <paramref name="colors"/> to <see cref="Count"/> slots; blank entries become null.</summary>
    internal static string?[] Normalize(IReadOnlyList<string?>? colors)
    {
        var slots = new string?[Count];
        if (colors is null)
            return slots;

        var length = Math.Min(colors.Count, Count);
        for (var i = 0; i < length; i++)
        {
            var color = colors[i];
            slots[i] = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
        }

        return slots;
    }

    /// <summary>Returns a copy of <paramref name="slots"/> where slot <paramref name="index"/> holds <paramref name="color"/>.</summary>
    internal static string?[] With(string?[] slots, int index, string? color)
    {
        var copy = (string?[])slots.Clone();
        copy[index] = string.IsNullOrWhiteSpace(color) ? null : color;
        return copy;
    }
}
