// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Pages.Drawing;

using Blazor.Extensions.Canvas.Canvas2D;
using Models;

/// <summary>
/// Class that all animations inherit from.
/// </summary>
public abstract class Animation
{
    /// <summary>
    /// The time the animation started.
    /// </summary>
    protected int StartTime { get; set; }
    
    /// <summary>
    /// The time the animation ended.
    /// </summary>
    protected Point2D Position { get; set; }
    
    /// <summary>
    /// Draws the current frame of the animation.
    /// </summary>
    /// <param name="currentTime">The current world time in frames.</param>
    /// <param name="context">The context to draw on.</param>
    public abstract Task Draw(int currentTime, Canvas2DContext context);

    /// <summary>
    /// Gets whether the animation is finished.
    /// </summary>
    /// <param name="currentTime">The current world time in frames.</param>
    /// <returns>Whether the animation is finished.</returns>
    public abstract bool GetIsFinished(int currentTime);
}