using System.Text.Json.Serialization;
using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;

namespace GUI.Components.Models;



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
    public Point2D P1 { get; private set; } = p1;

    /// <summary>
    /// The second corner of the wall.
    /// </summary>
    [JsonPropertyName("p2")]
    [JsonInclude]
    public Point2D P2 { get; private set; } = p2;
    
    /// <summary>
    /// Creates a traitless wall. Should only be used with JSON.
    /// </summary>
    public Wall() : this(new Point2D(0, 0), new Point2D(50, 50), -1) { }

    // Draws the top of the wall.
    public async Task DrawTop(Canvas2DContext context)
    {
        await context.SetFillStyleAsync(Color.ToString());
        await context.FillRectAsync(P1.X, P1.Y - Height, P2.X - P1.X, P2.Y - P1.Y);
    }
    
    // Draws the side of the wall.
    public async Task DrawSide(Canvas2DContext context)
    {
        await context.SetFillStyleAsync((Color*0.75).ToString());
        await context.FillRectAsync(P1.X, P1.Y, P2.X - P1.X, P2.Y - P1.Y);
    }
}