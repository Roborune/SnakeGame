using System.Text.Json.Serialization;

namespace GUI.Components.Models;

/// <summary>
/// Represents a wall in the world as spread between two points.
/// </summary>
public class Wall
{
    /// <summary>
    /// The ID of the wall.
    /// </summary>
    [JsonPropertyName("wall")]
    public int Id { get; private set; }
    
    /// <summary>
    /// The first corner of the wall.
    /// </summary>
    [JsonPropertyName("p1")]
    public Point2D P1 { get; private set; }
    
    /// <summary>
    /// The second corner of the wall.
    /// </summary>
    [JsonPropertyName("p2")]
    public Point2D P2 { get; private set; }
    
    /// <summary>
    /// Creates a new wall with the given ID that spans two points.
    /// </summary>
    /// <param name="id">ID of the wall.</param>
    /// <param name="p1">First point.</param>
    /// <param name="p2">Second point.</param>
    public Wall (int id, Point2D p1, Point2D p2)
    {
        Id = id;
        P1 = p1;
        P2 = p2;
    }
}