// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Pages.Drawing;

using Blazor.Extensions.Canvas.Canvas2D;

/// <summary>
/// An interface attached to objects that can be drawn in an isometric view.
/// </summary>
public interface IIsometricDrawable
{
    /// <summary>
    /// Draws the "top" of the object.
    /// </summary>
    public Task DrawTop(Canvas2DContext context);
    
    /// <summary>
    /// Draws the "side" of the object. Rendered under the top.
    /// </summary>
    public Task DrawSide(Canvas2DContext context);
}