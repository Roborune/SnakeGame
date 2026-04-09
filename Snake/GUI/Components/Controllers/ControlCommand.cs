// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

using System.Text.Json.Serialization;

namespace GUI.Components.Controllers;

/// <summary>
/// Represents a movement command for a snake sent to the server.
/// </summary>
/// <param name="movementDirection">The direction to move in. can be:
/// <list type="bullet">
///     <item>Up</item>
///     <item>Down</item>
///     <item>Left</item>
///     <item>Right</item>
///     <item>None</item>
/// </list>
/// </param>
public class ControlCommand(string movementDirection)
{
    /// <summary>
    /// The direction in which to try to move.
    /// </summary>
    [JsonPropertyName("moving")]
    public string Moving {get; set;} = movementDirection;
}