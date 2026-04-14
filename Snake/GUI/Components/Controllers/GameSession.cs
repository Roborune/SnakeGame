namespace GUI.Components.Controllers;
using MySql.Data.MySqlClient;

/// <summary>
/// Handles connection b/w the MySql Server and game session TODO
/// </summary>
public class GameSession : IDisposable
{
   
    /// <summary>
    /// 
    /// </summary>
    private const string ConnectionString = "server=atr.eng.utah.edu;" +
                                            "database=u1050949;" +
                                            "uid=u1050949;" +
                                            "password=password123";

    /// <summary>
    /// 
    /// </summary>
    private readonly MySqlConnection _connection;
    /// <summary>
    /// 
    /// </summary>
    private readonly int _gameId;
    
    /// <summary>
    /// 
    /// </summary>
    public GameSession()
    {
        _connection = new  MySqlConnection(ConnectionString);

        try
        {
            _connection.Open();
            // Adds start time to game instance
            SendCommand($"INSERT INTO Games (Start) VALUES ('{DateTime.Now:yyyy-MM-dd H:mm:ss}')");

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

    private void SendCommand(string command)
    {
        using MySqlCommand c = _connection.CreateCommand();
        c.CommandText = command;
        c.ExecuteNonQuery();
    }


    public void Dispose()
    {
        SendCommand($"UPDATE Games SET End = '{DateTime.Now:yyyy-MM-dd H:mm:ss}' WHERE Id = {_gameId}");
        _connection.Close();
    }
}