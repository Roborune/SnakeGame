// <copyright file="ChatServer.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 3/24/2026 </date>

using Networking;

// ReSharper disable once CheckNamespace
namespace Chatting;

/// <summary>
///   A simple ChatServer that handles clients separately and replies with a static message.
/// </summary>
public abstract class ChatServer
{
    /// <summary>
    ///   The main program.
    /// </summary>
    private static void Main(string[] _)
    {
        lock (_clients)
        {
            _clients = new HashSet<NetworkConnection>();
        }
        Server.StartServer(HandleConnect, 11_000);
        Console.Read(); // don't stop the program.
    }

    private static HashSet<NetworkConnection> _clients;

    /// <summary>
    ///   <pre>
    ///     When a new connection is established, enter a loop that receives from and
    ///     replies to a client.
    ///   </pre>
    /// </summary>
    ///
    private static void HandleConnect(NetworkConnection connection)
    {
        // handle all messages until disconnect.
        try
        {
            connection.Send("Enter username:");
            string name = connection.ReadLine();
            connection.Send("Connected!");

            lock (_clients)
            {
                _clients.Add(connection);
            }
            
            while (true)
            {
                string message = connection.ReadLine();
                lock (_clients)
                {
                    foreach (NetworkConnection client in _clients)
                    {
                        client.Send($"[{name}] {message}");
                    }
                }
            }
        }
        catch (Exception) // End connection on exception
        {
            lock (_clients)
            {
                _clients.Remove(connection);
                connection.Disconnect();
            }
        }
    }
}