using System.Collections.Generic;
using Mjonir.Collections;

namespace Mjonir;

/// <summary>
/// Represents a collection of <see cref="Point"/> values that can be individually accessed by index.
/// </summary>
public sealed class Points : MjonirList<Point>
{
    public Points()
    {
        
    }

    public Points(IEnumerable<Point> points) : base(points)
    {
        
    }
}
