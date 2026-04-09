// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Pages.Drawing;

using Blazor.Extensions.Canvas.Canvas2D;
using Models;

/// <summary>
/// Represents a message from the server that can be drawn on the screen and fades over time.
/// </summary>
public class ServerMessage : Animation
{
    /// <summary>
    /// The text displayed in the message.
    /// </summary>
    private readonly string _text;
    
    /// <summary>
    /// The color of the message.
    /// </summary>
    private readonly Color _color;
    
    /// <summary>
    /// The time (in frames) it takes for the message to fade.
    /// </summary>
    private readonly int _fadeTime;
    
    /// <summary>
    /// Creates a new server message with the given properties for rendering.
    /// </summary>
    /// <param name="text">The text of the message.</param>
    /// <param name="position">The initial position of the message.</param>
    /// <param name="color">The color of the message.</param>
    /// <param name="startTime"></param>
    /// <param name="fadeTime"></param>
    public ServerMessage(string text, Point2D position, Color color, int startTime, int fadeTime)
    {
        _text = text;
        Position = position;
        _color = color;
        StartTime = startTime;
        _fadeTime = fadeTime;
    }
    
    // Draws the server message.
    public override async Task Draw(int currentTime, Canvas2DContext context)
    {
        await context.SetFillStyleAsync($"{_color}{Math.Clamp(255*2 - (currentTime - StartTime) * 255*2, 0, 255) / _fadeTime:X2}");
        await context.FillTextAsync(_text, Position.X, Position.Y);
    }

    // Whether the server message is done fading.
    public override bool GetIsFinished(int currentTime) => StartTime + _fadeTime < currentTime;

    /// <summary>
    /// Moves the server message up the screen the given number of pixels.
    /// </summary>
    /// <param name="pixels">Number of pixels to move the server message.</param>
    public void MoveUp(int pixels)
    {
        Position = new Point2D(Position.X, Position.Y - pixels);
    }
}