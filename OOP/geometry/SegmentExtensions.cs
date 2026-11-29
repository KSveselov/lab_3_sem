using System.Collections.Generic;
using Avalonia.Media;
using Geometry;

namespace GeometryPainting;

public static class SegmentExtensions
{

    private static readonly Dictionary<Segment, Color> ColorsBySegment = new();

    public static void SetColor(this Segment segment, Color color)
    {
        ColorsBySegment[segment] = color;
    }

    public static Color GetColor(this Segment segment)
    {
        if(ColorsBySegment.TryGetValue(segment, out var color))
        {
            return color;
        } 
        return Colors.Black;
        
    }
}
