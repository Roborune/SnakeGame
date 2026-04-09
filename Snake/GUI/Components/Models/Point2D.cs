// <authors> Josh Verhaaren and Roanan Hammons </authors>
// <date> 4/9/2026 </date>

namespace GUI.Components.Models;

/// <summary>
/// A point or direction on a 2D plane.
/// </summary>
/// <param name="x">The X coordinate of the point OR the X component of the vector.</param>
/// <param name="y">The Y coordinate of the point OR the Y component of the vector.</param>
public struct Point2D(int x, int y)
{
    /// <summary>
    /// Integer containing the X coordinate on a 2d plane.
    /// </summary>
    public int  X { get; set; } = x;
    /// <summary>
    ///  Integer containing the Y coordinate on a 2d plane.
    /// </summary>
    public int Y { get; set; } = y;


    /// <summary>
    /// Adds two points component-wise.
    /// </summary>
    /// <param name="a">First point.</param>
    /// <param name="b">Second point.</param>
    /// <returns>New point added component-wise.</returns>
    public static Point2D operator +(Point2D a, Point2D b)
    {
        return new Point2D(a.X + b.X, a.Y + b.Y);
    }
    
    /// <summary>
    /// Subtracts two points component-wise.
    /// </summary>
    /// <param name="a">First point.</param>
    /// <param name="b">Second point.</param>
    /// <returns>New point subtracted component-wise.</returns>
    public static Point2D operator -(Point2D a, Point2D b)
    {
        return new Point2D(a.X - b.X, a.Y - b.Y);
    }

    /// <summary>
    /// Multiplies a point by a double.
    /// </summary>
    /// <param name="a">Point.</param>
    /// <param name="b">Double.</param>
    /// <returns>The scaled point.</returns>
    public static Point2D operator *(Point2D a, double b)
    {
        return new Point2D((int)(a.X * b), (int)(a.Y * b));
    }
}