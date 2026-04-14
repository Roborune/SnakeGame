namespace GUI.Components.Controllers;

using Models;
using MySql.Data.MySqlClient;

/// <summary>
/// Handles client connection with game database. Represents a certain game's data within the database
/// and automatically connects on construction.
/// </summary>
public class GameSession : IDisposable
{
   
    /// <summary>
    /// Connection data for database.
    /// </summary>
    private const string ConnectionString = "server=atr.eng.utah.edu;" +
                                            "database=u1050949;" +
                                            "uid=u1050949;" +
                                            "password=password123";

    /// <summary>
    /// The connection to the database.
    /// </summary>
    private readonly MySqlConnection _connection;
    
    /// <summary>
    /// The ID of the game session.
    /// </summary>
    private readonly int _gameId;
    
    /// <summary>
    /// The max scores of the player associated with their id.
    /// </summary>
    private readonly Dictionary<int, int> _playerMaxScores = new Dictionary<int, int>();
    
    /// <summary>
    /// Creates a new game session and creates an entry for it in the database.
    /// </summary>
    public GameSession()
    {
        _connection = new  MySqlConnection(ConnectionString);

        try
        {
            _connection.Open();
            // Adds start time to game instance
            SendCommand($"INSERT INTO Games (Start) VALUES ('{GetCurrentTime()}')");

            // Create command for getting id
            using MySqlCommand c = _connection.CreateCommand();
            c.CommandText = "SELECT LAST_INSERT_ID()";
            
            // Get id
            using MySqlDataReader reader = c.ExecuteReader();
            reader.Read();
            _gameId = (int)reader.GetInt64(0);
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

    }

    /// <summary>
    /// Update's a player's info in the database. If the player is not added,
    /// this will create an entry for them with the current time. It also adds
    /// a ending time on disconnect.
    /// </summary>
    /// <param name="player">Player to update.</param>
    public void UpdatePlayerData(Snake player)
    {
        if (!_playerMaxScores.ContainsKey(player.Id))
        {
            _playerMaxScores.Add(player.Id, player.Score);
            
            SendCommand("INSERT INTO Players (GameId, PlayerId, Name, MaxScore, EnterTime)" 
                        + $"VALUES ({_gameId}, {player.Id}, {player.Name}, {player.Score}, '{GetCurrentTime()}')");
        }
        else
        {
            if (player.Score > _playerMaxScores[player.Id])
            {
                _playerMaxScores[player.Id] = player.Score;
                SendCommand($"UPDATE Players SET MaxScore = {player.Score} WHERE GameId = {_gameId}");
            }

            if (player.Disconnected)
            {
                SendCommand($"UPDATE Players SET LeaveTime = '{GetCurrentTime()}' WHERE GameId = {_gameId}");
            }
        }
    }

    /// <summary>
    /// Gets the current time formatted for the database.
    /// </summary>
    /// <returns>The current time formatted.</returns>
    private string GetCurrentTime()
    {
        return DateTime.Now.ToString("yyyy-MM-dd H:mm:ss");
    }

    /// <summary>
    /// Sends a MYSQL command to the database.
    /// </summary>
    /// <param name="command">Command to send.</param>
    private void SendCommand(string command)
    {
        using MySqlCommand c = _connection.CreateCommand();
        c.CommandText = command;
        c.ExecuteNonQuery();
    }

    /// <summary>
    /// Disconnects from the database and sets the end time of the game.
    /// </summary>
    public void Dispose()
    {
        SendCommand($"UPDATE Games SET End = '{GetCurrentTime()}' WHERE Id = {_gameId}");
        _connection.Close();
    }
}