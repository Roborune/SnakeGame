// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Models;

using System.Text.Json.Serialization;
using Blazor.Extensions.Canvas.Canvas2D;
using Pages.Drawing;

/// <summary>
/// Represents a wall in the world as spread between two points.
/// </summary>
/// <param name="p1">First point in 2D space.</param>
/// <param name="p2">Second point in 2D space.</param>
/// <param name="id">The id of the wall.</param>
public class Wall(Point2D p1, Point2D p2, int id) : IIsometricDrawable
{
    /// <summary>
    /// The height of the wall.
    /// </summary>
    private const int Height = 7;
    
    /// <summary>
    /// The color of the wall.
    /// </summary>
    private static readonly Color Color = new Color(128, 128, 128);

    /// <summary>
    /// The ID of the wall.
    /// </summary>
    [JsonRequired, JsonInclude]
    [JsonPropertyName("wall")]
    public int Id { get; private set; } = id;

    /// <summary>
    /// The first corner of the wall.
    /// </summary>
    [JsonPropertyName("p1")]
    [JsonInclude]
    public Point2D P1 { get;
        private set
        {
            field = value;
            
            if (P1.Y + P1.X > P2.Y + P2.X)
            {
                _max = P1;
                _min = P2;
            }
            else
            {
                _max = P2;
                _min = P1;
            }
        } 
    } = p1;

    /// <summary>
    /// The second corner of the wall.
    /// </summary>
    [JsonPropertyName("p2")]
    [JsonInclude]
    public Point2D P2 { get;
        private set
        {
            field = value;
            
            if (P1.Y + P1.X > P2.Y + P2.X)
            {
                _max = P1;
                _min = P2;
            }
            else
            {
                _max = P2;
                _min = P1;
            }
        } 
    } = p2;
    
    /// <summary>
    /// The leftmost/topmost point to draw the wall from.
    /// </summary>
    private Point2D _min;
    
    /// <summary>
    /// The rightmost/bottommost point to draw the wall from.
    /// </summary>
    private Point2D _max;
    
    /// <summary>
    /// Creates a traitless wall. Should only be used with JSON.
    /// </summary>
    public Wall() : this(new Point2D(0, 0), new Point2D(50, 50), -1) { }

    // Draws the top of the wall.
    public async Task DrawTop(Canvas2DContext context)
    {
        await context.SetFillStyleAsync(Color.ToString());
        await context.FillRectAsync(_min.X - 25, _min.Y - Height - 25, _max.X - _min.X + 50, _max.Y - _min.Y + 50);
    }
    
    // Draws the side of the wall.
    public async Task DrawSide(Canvas2DContext context)
    {
        await context.SetFillStyleAsync((Color*0.75).ToString());
        await context.FillRectAsync(_min.X - 25, _min.Y - 25, _max.X - _min.X + 50, _max.Y - _min.Y + 50);
    }
}