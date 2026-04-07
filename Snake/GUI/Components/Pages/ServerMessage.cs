using Blazor.Extensions.Canvas.Canvas2D;
using GUI.Components.Models;

namespace GUI.Components.Pages;

public class ServerMessage : Animation
{
    private string _text;
    private Color _color;
    private int _fadeTime;
    
    public ServerMessage(string text, Point2D position, Color color, int startTime, int fadeTime)
    {
        _text = text;
        Position = position;
        _color = color;
        StartTime = startTime;
        _fadeTime = fadeTime;
    }
    
    public override async Task Draw(int currentTime, Canvas2DContext context)
    {
        //{255 - (currentTime - StartTime) * 255 / _fadeTime:X2}
        await context.SetFillStyleAsync(_color.ToString());
        await context.FillTextAsync(_text, Position.X, Position.Y);
    }

    public override bool GetIsFinished(int currentTime) => StartTime + _fadeTime < currentTime;

    public void MoveUp(int pixels)
    {
        Position -= new Point2D(Position.X, Position.Y - pixels);
    }
}