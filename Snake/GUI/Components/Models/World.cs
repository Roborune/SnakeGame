// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Models;

using Blazor.Extensions.Canvas.Canvas2D;
using Pages.Drawing;
using Microsoft.AspNetCore.Components;


/// <summary>
/// Represents a world for snakes with all characteristics.
/// </summary>
/// <param name="worldSize">The size of the world.</param>
public class World (Point2D worldSize)
{
    /// <summary>
    /// The walls within the world indexed by id.
    /// </summary>
    public Dictionary<int,Wall> Walls { get; } = new();
    
    /// <summary>
    /// The snakes within the world indexed by id.
    /// </summary>
    public Dictionary<int,Snake> Snakes { get; } = new();
    
    /// <summary>
    /// The powerups within the world indexed by id.
    /// </summary>
    public Dictionary<int, Powerup> Powerups { get; } = new();
    
    /// <summary>
    /// The animations in the world.
    /// </summary>
    private HashSet<Animation> Animations { get; } = new();
    
    /// <summary>
    /// The currently displayed server messages.
    /// </summary>
    private List<ServerMessage> ServerMessages { get; } = new();
    
    /// <summary>
    /// The current time (in frames).
    /// </summary>
    private int _time;
    
    /// <summary>
    /// Draws the entire world on the screen centered at the snake with the given id.
    /// </summary>
    /// <param name="id">The id of the snake to center drawing at.</param>
    /// <param name="context">The canvas to draw on.</param>
    /// <param name="backgroundImage">The background texture.</param>
    public async Task DrawFrame(int id, Canvas2DContext context, ElementReference backgroundImage)
    {
        lock (Snakes)
        {
            if (!Snakes.ContainsKey(id)) // Don't draw if no snake.
            {
                return;
            }
        }
        
        // Outside border color
        await context.SetFillStyleAsync("lightblue");
        await context.FillRectAsync(0, 0, 1000, 1000);
        
        // Clip bounds
        await context.BeginPathAsync();
        await context.RectAsync(0, 0, 1000, 1000);
        await context.ClipAsync();
        
        // Move camera position
        await context.SaveAsync();
        await context.TranslateAsync(500, 500);
        
        // Setup for drawing
        Snake playerSnake;
        List<IIsometricDrawable> drawables = new();
        List<Snake> snakes = new();
        
        // Powerups
        lock (Powerups)
        {
            List<int> toRemove = new();
            foreach (Powerup powerup in Powerups.Values)
            {
                if (!powerup.Died)
                {
                    drawables.Add(powerup);
                }
                else // Remove died powerups
                {
                    toRemove.Add(powerup.Id);
                    Animations.Add(new Particles(powerup.Location, _time, new Color(255, 0, 0), 5, 10,
                        1, 5, 30));
                }
            }
            foreach (int powerupId in toRemove)
            {
                Powerups.Remove(powerupId);
            }
        }
        
        // Snakes
        List<Snake> disconnected = new List<Snake>();
        lock (Snakes)
        {
            playerSnake =  Snakes[id];
            foreach (Snake snake in Snakes.Values)
            {
                drawables.Add(snake);
                snakes.Add(snake);

                // Death animation
                if (snake.Died)
                {
                    Animations.Add(new Particles(snake.Body[^1], _time, snake.GetSnakeColor(), 10, 3,
                        0, 10 + snake.Score / 3, 80));
                }
                
                // Disconnect
                if (snake.Disconnected)
                {
                    Animations.Add(new Particles(snake.Body[^1], _time, snake.GetSnakeColor(), 10, 3,
                        0, 10 + snake.Score / 3, 80));
                    disconnected.Add(snake);
                    AddServerMessage($"{snake.Name} disconnected.", new Color(255, 0, 0));
                }
                
                // Send message on join
                if (snake.Joined)
                {
                    AddServerMessage($"{snake.Name} connected.", snake.GetSnakeColor());
                }
            }

            // Remove disconnected snakes
            foreach (Snake snake in disconnected)
            {
                Snakes.Remove(snake.Id);
            }
        }
        
        // Walls
        lock (Walls)
        {
            foreach (Wall wall in Walls.Values)
            {
                drawables.Add(wall);
            }
        }
        await context.TranslateAsync(-playerSnake.Body[^1].X, -playerSnake.Body[^1].Y);
        
        // Draw ground
        await context.SetFillStyleAsync(await context.CreatePatternAsync(backgroundImage, RepeatPattern.Repeat));
        await context.FillRectAsync(-worldSize.X * 0.5, -worldSize.Y * 0.5, worldSize.X, worldSize.Y);

        // Draw isometrics
        foreach (IIsometricDrawable drawable in drawables)
        {
            await drawable.DrawSide(context);
        }
        foreach (IIsometricDrawable drawable in drawables)
        {
            await drawable.DrawTop(context);
        }

        // Draw animations
        int currentTime;
        lock (Animations)
        {
            _time++;
            currentTime = _time;
        }
        List<Animation> removeAnimations = new List<Animation>();
        foreach (Animation animation in Animations)
        {
            await animation.Draw(currentTime, context);
            if (animation.GetIsFinished(currentTime))
            {
                removeAnimations.Add(animation);
            }
        }

        // Delete finished animations
        foreach (Animation animation in removeAnimations)
        {
            Animations.Remove(animation);
        }

        // Draw snake names/scores
        await context.SetFillStyleAsync("black");
        await context.SetTextAlignAsync(TextAlign.Center);
        await context.SetFontAsync("10px arial");
        foreach (Snake snake in snakes)
        {
            await context.FillTextAsync($"{snake.Name} ({snake.Score})", snake.Body[^1].X, snake.Body[^1].Y - 20);
        }
        
        // Go back to view space
        await context.RestoreAsync();
        
        // Server message queue
        int removedMessages = 0;
        await context.SetTextAlignAsync(TextAlign.Left);
        await context.SetFontAsync("20px arial");
        for (int i = 0; i < ServerMessages.Count; i++)
        {
            if (ServerMessages[i].GetIsFinished(currentTime))
            {
                ServerMessages.RemoveAt(i);
                removedMessages++;
                i--;
                continue;
            }
            ServerMessages[i].MoveUp(removedMessages * 22);
            await ServerMessages[i].Draw(currentTime, context);
        }
    }

    /// <summary>
    /// Gets the position that a given server text should be.
    /// </summary>
    /// <param name="index">The index of the server text (higher is lower on the screen).</param>
    /// <returns>Point where text should be rendered.</returns>
    private Point2D GetServerTextPosition(int index)
    {
        return new Point2D(10, index * 22 + 50);
    }

    /// <summary>
    /// Adds a server message to the queue.
    /// </summary>
    /// <param name="message">Text to display.</param>
    /// <param name="color">Color of text.</param>
    private void AddServerMessage(string message, Color color)
    {
        ServerMessage serverMessage = new ServerMessage(message, GetServerTextPosition(ServerMessages.Count), 
            color, _time, 200);
        ServerMessages.Add(serverMessage);
    }
}