namespace BlazorColorPicker;

public interface IColorPickerService
{
    /// <summary>Opens the color picker and returns the selected color (or ColorSelected if cancelled).</summary>
    Task<string> ShowColorPicker(ColorPickerParameters parameters);

    /// <summary>
    /// Opens the Material palette and returns its full state (cell, sliders and color).
    /// Returns <see cref="ColorPickerParameters.PaletteChoice"/> unchanged if cancelled,
    /// and null when a custom palette (MyColorPallet) is used.
    /// </summary>
    Task<PaletteChoice?> ShowPaletteChoice(ColorPickerParameters parameters);

    /// <summary>
    /// Opens the color picker and returns the selected color, the palette state and the custom color bar.
    /// </summary>
    /// <remarks>
    /// The default implementation keeps existing implementations of this interface compiling:
    /// it only returns the color and the custom colors passed in.
    /// </remarks>
    async Task<ColorPickerResult> ShowColorPickerResult(ColorPickerParameters parameters)
    {
        var hex = await ShowColorPicker(parameters);
        return new ColorPickerResult(hex, null, parameters.CustomColors);
    }
}
