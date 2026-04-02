using System.Text.Json.Serialization;

namespace GUI.Components.Models;

/// <summary>
/// A powerup collectable by the snake.
/// </summary>
/// <param name="id">ID of the powerup.</param>
/// <param name="location">Location of the powerup.</param>
/// <param name="died">Whether the powerup was collected this frame.</param>
public class Powerup (int id, Point2D location, bool died = false)
{
    /// <summary>
    /// The ID of the powerup.
    /// </summary>
    [JsonPropertyName("power")]
    public int Id { get; private set; } = id;

    /// <summary>
    /// The location of the powerup.
    /// </summary>
    [JsonPropertyName("loc")]
    public Point2D Location { get; private set; } = location;

    /// <summary>
    /// Whether the powerup was removed this frame.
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
    /// TODO
    /// </summary>
    public void Collect()
    {
        // TODO
        Died = true;
    }
}