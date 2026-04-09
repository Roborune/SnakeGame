// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Pages.Drawing;

using Blazor.Extensions.Canvas.Canvas2D;
using Models;

/// <summary>
/// Represents a group of particles.
/// </summary>
public class Particles : Animation
{
    /// <summary>
    /// The number of frames the particles last.
    /// </summary>
    private readonly int _duration;
    
    /// <summary>
    /// The color of the particles.
    /// </summary>
    private readonly Color _color;
    
    /// <summary>
    /// The gravity constant to apply to the particles.
    /// </summary>
    private readonly int _gravity;
    
    /// <summary>
    /// The starting radius of each particle.
    /// </summary>
    private readonly int _radius;
    
    /// <summary>
    /// The array of all particles in the system.
    /// </summary>
    private readonly Particle[] _particles;
    
    /// <summary>
    /// Creates a new particle group.
    /// </summary>
    /// <param name="position">Center of the group.</param>
    /// <param name="startTime">Start time.</param>
    /// <param name="color">Color.</param>
    /// <param name="radius">Radius of particles.</param>
    /// <param name="force">Initial max force.</param>
    /// <param name="gravity">Gravity applied per frame.</param>
    /// <param name="count">Number of particles.</param>
    /// <param name="duration">Lifetime of particles in frames.</param>
    public Particles(Point2D position, int startTime, Color color, int radius, int force, int gravity, int count, int duration)
    {
        StartTime = startTime;
        _color = color;
        _radius = radius;
        _gravity = gravity;
        _duration =  duration;
        
        Random random = new();
        _particles = new Particle[count];
        for (int i = 0; i < _particles.Length; i++)
        {
            _particles[i] = new Particle(position, new Point2D(random.Next(-force, force), random.Next(-force, force)));
        }
    }
    
    // Draws all particles.
    public override async Task Draw(int currentTime, Canvas2DContext context)
    {
        await context.SetFillStyleAsync(_color.ToString());
        foreach (Particle particle in _particles)
        {
            int time = currentTime - StartTime;
            
            Point2D position = particle.InitialPosition + particle.InitialVelocity * time + new Point2D(0, (_gravity * time * time) / 2);
            
            await context.BeginPathAsync();
            await context.ArcAsync(position.X, position.Y, _radius * Math.Max(0.0, 1.0 - time / (double)_duration), 0, 360);
            await context.FillAsync();
        }
    }

    // Whether the particles are done.
    public override bool GetIsFinished(int currentTime) => StartTime + _duration < currentTime;

    /// <summary>
    /// A single particle.
    /// </summary>
    /// <param name="position">The position of the particle.</param>
    /// <param name="velocity">The velocity of the particle.</param>
    private class Particle (Point2D position, Point2D velocity)
    {
        public Point2D InitialPosition { get; set; } = position;
        public Point2D InitialVelocity { get; set; } = velocity;
    }
}