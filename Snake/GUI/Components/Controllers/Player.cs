// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Controllers;

using System.Text.Json;

/// <summary>
/// Handles inputs and connections for the client player.
/// </summary>
public class Player
{
    /// <summary>
    /// The network connection the player is connected to.
    /// </summary>
    private readonly NetworkConnection _networkConnection;
    
    /// <summary>
    /// The snake ID of the player.
    /// </summary>
    public int Id { get; private set; }
    
    /// <summary>
    /// Creates a player and connects them to the network.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="networkConnection"></param>
    public Player(string name, NetworkConnection networkConnection)
    {
        _networkConnection = networkConnection;
        networkConnection.Send(name);
        if (!int.TryParse(networkConnection.ReadLine(), out int id))
        {
            throw new ArgumentException("Network returned an invalid id.");
        }

        Id = id;
    }
        
    /// <summary>
    /// Sends player keypresses to server.
    /// </summary>
    /// <param name="key">Inputted keyboard press.</param>
    public void SendPlayerInput(string key)
    {
        string direction = (key.ToLower()) switch
        {
            "a" or "arrowleft" => "left",
            "d" or "arrowright" => "right",
            "w" or "arrowup" => "up",
            "s" or "arrowdown" => "down",
            _ => "none"
        };
        _networkConnection.Send(JsonSerializer.Serialize(new ControlCommand(direction)));
    }
}