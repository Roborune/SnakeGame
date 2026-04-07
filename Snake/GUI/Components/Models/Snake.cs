
using System.Text.Json.Serialization;
using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;

namespace GUI.Components.Models;

/// <summary>
/// Represents a snake/player.
/// </summary>
/// <param name="id">The ID of the snake.</param>
/// <param name="name">The name of the snake.</param>
/// <param name="body">The points representing the body of the snake ending with the head.</param>
/// <param name="facingDirection">The direction the snake is facing/moving.</param>
/// <param name="score">The score of the snake.</param>
/// <param name="died">Whether the snake died this frame.</param>
/// <param name="alive">Whether the snake is currently alive.</param>
/// <param name="disconnected">Whether the snake disconnected this frame.</param>
/// <param name="joined">Whether the snake joined this frame.</param>
public class Snake(int id, string name, List<Point2D> body, Point2D facingDirection,
    int score, bool died, bool alive, bool disconnected, bool joined) : IIsometricDrawable
{

    /// <summary>
    /// The height of the snake.
    /// </summary>
    private const int Height = 5;
    
    /// <summary>
    /// The ID of the powerup.
    /// </summary>
    [JsonRequired, JsonInclude]
    [JsonPropertyName("snake")]
    public int Id { get; private set; } = id;

    /// <summary>
    /// Name of player.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("name")] 
    public string Name { get; private set; } = name;

    /// <summary>
    /// List of positions the body travels.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("body")] 
    public List<Point2D> Body { get; private set; } = body;
    
    /// <summary>
    /// Direction the snake is currently facing.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("dir")]
    public Point2D FacingDirection { get; private set; } = facingDirection;

    /// <summary>
    /// The players score.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("score")] 
    public int Score { get; private set; } = score;

    /// <summary>
    /// If the player is currently alive.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("alive")] 
    public bool Alive { get; private set; } = alive;

    /// <summary>
    /// Whether the snake died this frame.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("died")]
    public bool Died { get; set; } = died;


    /// <summary>
    ///  Whether the player disconnected this frame.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("disconnected")]
    public bool Disconnected { get;
        private set
        {
            //TODO: animation or something?
            field = value;
        }
    } = disconnected;
    
    /// <summary>
    /// Whether the player joined this frame.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("joined")] 
    public bool Joined { get;
        private set
        {
            //TODO: animation or something?
            field = value;
        } 
    }  = joined;
    
    /// <summary>
    /// Creates a traitless snake. Should only be used with JSON.
    /// </summary>
    public Snake() : this(-1, "", new List<Point2D>(), new Point2D(), 0, 
        false, false, false, false)
    {
    }

    // Draws the top of the snake.
    public async Task DrawTop(Canvas2DContext context)
    {
        if (!Alive) return;
        
        // Setup
        await context.SetStrokeStyleAsync(GetSnakeColor());
        await context.SetLineWidthAsync(10);
        await context.SetLineCapAsync(LineCap.Round);
        await context.SetLineJoinAsync(LineJoin.Round);
        
        // Draw body
        await context.MoveToAsync(Body[0].X, Body[0].Y - Height);
        await context.BeginPathAsync();
        foreach (Point2D point in Body)
        {
            await context.LineToAsync(point.X, point.Y - Height);
        }
        await context.StrokeAsync();
        
        // White of eyes
        int eyespan = 5;
        await context.SetFillStyleAsync("white");
        await context.BeginPathAsync();
        await context.ArcAsync(Body[^1].X + FacingDirection.Y*eyespan, Body[^1].Y  + FacingDirection.X*eyespan  - Height, 4, 0, 360);
        await context.FillAsync();
        
        await context.BeginPathAsync();
        await context.ArcAsync(Body[^1].X + FacingDirection.Y*-eyespan, Body[^1].Y  + FacingDirection.X*-eyespan  - Height, 4, 0, 360);
        await context.FillAsync();
        
        // Pupils
        await context.SetFillStyleAsync("black");
        await context.BeginPathAsync();
        await context.ArcAsync(Body[^1].X + FacingDirection.Y*eyespan, Body[^1].Y  + FacingDirection.X*eyespan  - Height, 2, 0, 360);
        await context.FillAsync();
        
        await context.BeginPathAsync();
        await context.ArcAsync(Body[^1].X + FacingDirection.Y*-eyespan, Body[^1].Y  + FacingDirection.X*-eyespan  - Height, 2, 0, 360);
        await context.FillAsync();

    }

    // Draws the side of the snake.
    public async Task DrawSide(Canvas2DContext context)
    {
        if (!Alive) return;
        
        // Setup
        await context.SetStrokeStyleAsync(GetSnakeColor() * 0.75);
        await context.SetLineWidthAsync(10);
        await context.SetLineCapAsync(LineCap.Round);
        await context.SetLineJoinAsync(LineJoin.Round);
        
        // Draw body
        await context.BeginPathAsync();
        await context.MoveToAsync(Body[0].X, Body[0].Y - Height);
        foreach (Point2D point in Body)
        {
            await context.LineToAsync(point.X, point.Y);
        }
        await context.LineToAsync(Body[^1].X, Body[^1].Y - Height);
        await context.StrokeAsync();
    }

    /// <summary>
    /// Converts a snake ID to the color of the player.
    /// </summary>
    /// <param name="id">The ID of the player.</param>
    /// <returns>The color of the player.</returns>
    public Color GetSnakeColor()
    {
        Color color = (Id % 8) switch
        {
            0 => new Color(255, 0, 0), // Red
            1 => new Color(255, 128, 0), // Orange
            2 => new Color(255, 255, 0), // Yellow
            3 => new Color(0, 255, 0), // Green
            4 => new Color(0, 255, 255), // Aqua
            5 => new Color(0, 0, 255), // Blue
            6 => new Color(128, 0, 255), // Purple
            7 => new Color(255, 0, 255), // Pink
            _ => new Color()
        };

        double brightness = (3 - (Id / 8) % 3) * 0.3333;
        color *= brightness;
        color.R += 255 - (int)(brightness * 255);
        color.G += 255 - (int)(brightness * 255);
        color.B += 255 - (int)(brightness * 255);
        return color;
    }
}