
using System.Text.Json.Serialization;

namespace GUI.Components.Models;

public class Snake(int id, string name, List<Point2D> body, Point2D facingDirection,
    int score, bool died, bool alive, bool disconnected, bool joined)
{
    /// <summary>
    /// The ID of the powerup.
    /// </summary>
    [JsonPropertyName("snake")]
    public int Id { get; private set; } = id;

    /// <summary>
    /// Name of player.
    /// </summary>
    [JsonPropertyName("name")] 
    public string Name { get; private set; } = name;

    /// <summary>
    /// List of positions the body travels.
    /// </summary>
    [JsonPropertyName("body")] 
    public List<Point2D> Body { get; private set; } = body;
    
    /// <summary>
    /// Direction the snake is currently facing.
    /// </summary>
    [JsonPropertyName("facingDirection")]
    public Point2D FacingDirection { get; private set; } = facingDirection;

    /// <summary>
    /// The players score.
    /// </summary>
    [JsonPropertyName("score")] 
    public int Score { get; private set; } = score;

    /// <summary>
    /// If the player is currently alive.
    /// </summary>
    [JsonPropertyName("alive")] 
    public bool Alive { get; private set; } = alive;

    /// <summary>
    /// Whether the snake died this frame.
    /// </summary>
    [JsonPropertyName("died")]
    [JsonInclude]
    private bool Died
    {
        get;
        set
        {
            //TODO: animation or something?
            field = value;
        }
    } = died;

    
    /// <summary>
    ///  Whether the player disconnected this frame.
    /// </summary>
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
    [JsonPropertyName("joined")] 
    public bool Joined { get;
        private set
        {
            //TODO: animation or something?
            field = value;
        } 
    }  = joined;


    /// <summary>
    /// TODO
    /// </summary>
    public void Die()
    {
        // TODO
        Died = true;
    }
}