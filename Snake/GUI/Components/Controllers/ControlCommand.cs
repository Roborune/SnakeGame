using System.Text.Json.Serialization;

namespace Networking;

public class ControlCommand(string movementDirection)
{
    [JsonPropertyName("moving")]
    public string Moving {get; set;} = movementDirection;
}