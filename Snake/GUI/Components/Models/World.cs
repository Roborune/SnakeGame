using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Pages;
using Networking;

namespace GUI.Components.Models;

public class World
{
    public Dictionary<int,Wall> Walls { get; } = new();
    public Dictionary<int,Snake> Snakes { get; } = new();
    public Dictionary<int, Powerup> Powerups { get; } = new();
    
    private readonly Point2D _worldSize = new(1000, 1000); // TODO change world size later.
    
    public async Task DrawFrame(int id, Canvas2DContext context)
    {
        await context.BeginBatchAsync();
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
        
        List<IIsometricDrawable> drawbles = new();
        List<Snake> snakes = new();

        await context.SetFillStyleAsync("lightblue");
        await context.FillRectAsync(0, 0, _worldSize.X, _worldSize.Y);
        
        lock (Powerups)
        {
            foreach (Powerup powerup in Powerups.Values)
            {
                drawbles.Add(powerup);
            }
        }
        lock (Snakes)
        {
            foreach (Snake snake in Snakes.Values)
            {
                drawbles.Add(snake);
                snakes.Add(snake);
            }
        }
        lock (Walls)
        {
            foreach (Wall wall in Walls.Values)
            {
                drawbles.Add(wall);
            }
        }

        foreach (IIsometricDrawable drawable in drawbles)
        {
            await drawable.DrawSide(context);
        }
        foreach (IIsometricDrawable drawable in drawbles)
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