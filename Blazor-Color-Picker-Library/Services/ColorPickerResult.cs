namespace BlazorColorPicker;

/// <summary>
/// Everything the color picker returns when it closes.
/// </summary>
/// <param name="Hex">Selected color, or <see cref="ColorPickerParameters.ColorSelected"/> if cancelled.</param>
/// <param name="PaletteChoice">Material palette state (cell and sliders), or null with a custom palette.</param>
/// <param name="CustomColors">
/// Custom color bar slots (null = empty slot), including changes made before a cancel.
/// Null when <see cref="ColorPickerParameters.ShowCustomColorBar"/> is off or a custom palette is used.
/// </param>
public sealed record ColorPickerResult(string Hex, PaletteChoice? PaletteChoice, IReadOnlyList<string?>? CustomColors);
