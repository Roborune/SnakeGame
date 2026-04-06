using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;
using Networking;

namespace GUI.Components.Models;

public class World (Point2D worldSize)
{
    public Dictionary<int,Wall> Walls { get; } = new();
    public Dictionary<int,Snake> Snakes { get; } = new();
    public Dictionary<int, Powerup> Powerups { get; } = new();
    
    public async Task DrawFrame(int id, Canvas2DContext context)
    {
        lock (Snakes)
        {
            if (!Snakes.ContainsKey(id)) // Don't draw if no snake.
            {
                return;
            }
        }
        
        await context.BeginBatchAsync();
        
        await context.SetFillStyleAsync("lightblue");
        await context.FillRectAsync(0, 0, 1000, 1000);
        
        await context.BeginPathAsync();
        await context.RectAsync(0, 0, 1000, 1000);
        await context.ClipAsync();
        
        await context.SaveAsync();

        await context.TranslateAsync(500, 500);
        Snake playerSnake;
        lock (Snakes)
        {
            playerSnake =  Snakes[id];
        }
        await context.TranslateAsync(-playerSnake.Body[^1].X, -playerSnake.Body[^1].Y);
        
        List<IIsometricDrawable> drawables = new();
        List<Snake> snakes = new();

        await context.SetFillStyleAsync("lightblue");
        await context.FillRectAsync(0, 0, worldSize.X, worldSize.Y);
        
        lock (Powerups)
        {
            foreach (Powerup powerup in Powerups.Values)
            {
                drawables.Add(powerup);
            }
        }
        lock (Snakes)
        {
            foreach (Snake snake in Snakes.Values)
            {
                drawables.Add(snake);
                snakes.Add(snake);
            }
        }
        lock (Walls)
        {
            foreach (Wall wall in Walls.Values)
            {
                drawables.Add(wall);
            }
        }

        foreach (IIsometricDrawable drawable in drawables)
        {
            await drawable.DrawSide(context);
        }
        foreach (IIsometricDrawable drawable in drawables)
        {
            await drawable.DrawTop(context);
        }

        await context.SetFillStyleAsync("black");
        foreach (Snake snake in snakes)
        {
            await context.FillTextAsync($"{snake.Name} ({snake.Score})", snake.Body[^1].X, snake.Body[^1].Y);
        }


        await context.RestoreAsync();
        await context.EndBatchAsync();
    }
}