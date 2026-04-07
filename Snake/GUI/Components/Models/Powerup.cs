using System.Text.Json.Serialization;
using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;

namespace GUI.Components.Models;

/// <summary>
/// A powerup collectable by the snake.
/// </summary>
/// <param name="id">ID of the powerup.</param>
/// <param name="location">Location of the powerup.</param>
/// <param name="died">Whether the powerup was collected this frame.</param>
public class Powerup (int id, Point2D location, bool died = false) : IIsometricDrawable
{
    /// <summary>
    /// The height of the powerup.
    /// </summary>
    private const int Height = 5;

    /// <summary>
    /// The radius of the powerup.
    /// </summary>
    private const int Radius = 8;
    
    /// <summary>
    /// The color of the powerup.
    /// </summary>
    private static readonly Color Color = new Color(255, 60, 60);
    
    /// <summary>
    /// The ID of the powerup.
    /// </summary>
    [JsonRequired, JsonInclude]
    [JsonPropertyName("power")]
    public int Id { get; private set; } = id;

    /// <summary>
    /// The location of the powerup.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("loc")]
    public Point2D Location { get; private set; } = location;

    /// <summary>
    /// Whether the powerup was removed this frame.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("died")]
    public bool Died
    {
        get;
        private set
        {
            //TODO: animation or something?
            field = value;
        }
    } = died;
    
    /// <summary>
    /// Creates a traitless powerup. Should only be used with JSON.
    /// </summary>
    public Powerup() : this(-1, new  Point2D()) { }

    // Draws the top of the powerup.
    public async Task DrawTop(Canvas2DContext context)
    {
        await context.SetFillStyleAsync(Color.ToString());
        await context.BeginPathAsync();
        await context.ArcAsync(Location.X, Location.Y - Height, Radius, 0, 360);
        await context.FillAsync();
    }

    // Draws the side of the powerup.
    public async Task DrawSide(Canvas2DContext context)
    {
        await context.SetFillStyleAsync((Color * 0.75).ToString());
        
        // Circle
        await context.BeginPathAsync();
        await context.ArcAsync(Location.X, Location.Y, Radius, 0, 360);
        await context.FillAsync();
        
        // Conncecting side
        await context.FillRectAsync(Location.X - Radius, Location.Y - Height, Radius * 2, Height);
    }
}