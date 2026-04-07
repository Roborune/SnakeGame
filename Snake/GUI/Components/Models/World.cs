using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;
using Microsoft.AspNetCore.Components;
using Networking;

namespace GUI.Components.Models;

public class World (Point2D worldSize)
{
    public Dictionary<int,Wall> Walls { get; } = new();
    public Dictionary<int,Snake> Snakes { get; } = new();
    public Dictionary<int, Powerup> Powerups { get; } = new();
    private HashSet<Animation> Animations { get; } = new();
    
    private int _time;
    private double _pTime;
    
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
        List<Snake> connected = new List<Snake>();
        lock (Snakes)
        {
            playerSnake =  Snakes[id];
            foreach (Snake snake in Snakes.Values)
            {
                drawables.Add(snake);
                snakes.Add(snake);

                if (snake.Died)
                {
                    Animations.Add(new Particles(snake.Body[^1], _time, snake.GetSnakeColor(), 10, 3,
                        0, 10, 80));
                }
                if (snake.Disconnected)
                {
                    Animations.Add(new Particles(snake.Body[^1], _time, snake.GetSnakeColor(), 10, 3,
                        0, 10, 80));
                    disconnected.Add(snake);
                }
                if (snake.Joined)
                {
                    connected.Add(snake);
                }
            }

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
        
        await context.RestoreAsync();
    }
}