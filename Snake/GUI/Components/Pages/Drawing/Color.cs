// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Pages.Drawing;

/// <summary>
/// Represents a color. Can use ToString to convert to a usable style for Blazor.
/// </summary>
/// <param name="r">Red (between 0 and 255).</param>
/// <param name="g">Green (between 0 and 255).</param>
/// <param name="b">Blue (between 0 and 255).</param>
public struct Color (int r, int g, int b)
{
    /// <summary>
    /// Red (clamped between 0 and 255).
    /// </summary>
    public int R
    {
        get;
        set => field =  Math.Clamp(value, 0, 255);
    } = r;

    /// <summary>
    /// Green (clamped between 0 and 255).
    /// </summary>
    public int G
    {
        get;
        set => field =  Math.Clamp(value, 0, 255);
    } = g;

    /// <summary>
    /// Blue (clamped between 0 and 255).
    /// </summary>
    public int B
    {
        get;
        set => field =  Math.Clamp(value, 0, 255);
    } = b;

    /// <summary>
    /// Default white color.
    /// </summary>
    public Color() : this(255, 255, 255) { }

    /// <summary>
    /// Multiplies a color by a scalar component-wise.
    /// </summary>
    /// <param name="color">The color to multiply.</param>
    /// <param name="value">The scalar to multiply the color by.</param>
    /// <returns>The color scaled by the multiple.</returns>
    public static Color operator *(Color color, double value)
    {
        return new Color((int)(color.R * value), (int)(color.G * value), (int)(color.B * value));
    }
    
    /// <summary>
    /// Multiplies a color by a scalar component-wise.
    /// </summary>
    /// <param name="value">The scalar to multiply the color by.</param>
    /// <param name="color">The color to multiply.</param>
    /// <returns>The color scaled by the multiple.</returns>
    public static Color operator *(double value, Color color)
    {
        return color * value;
    }
    
    /// <summary>
    /// Converts the color to a usable style string.
    /// </summary>
    /// <returns>Style string.</returns>
    public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";
    
    /// <summary>
    /// Converts the color to a usable style string.
    /// </summary>
    /// <returns>Style string.</returns>
    public static implicit operator string (Color color) => color.ToString();
    
}