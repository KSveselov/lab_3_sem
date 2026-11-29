namespace Geometry;

public class Vector
{
    public double X;
    public double Y;

    public double GetLength()
    {
        return Geometry.GetLength(this);
    }

    public Vector Add(Vector other)
    {
        return Geometry.Add(this, other);
    }

    public bool Belongs(Segment segment)
    {
        return Geometry.IsVectorInSegment(this, segment);
    }
}


public class Geometry
{
    public static double GetLength(Vector vec)
    {
       return Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y); 
    }

    public static double GetLength(Segment segment)
    {
        return GetLength(new Vector
        {
            X = segment.End.X - segment.Begin.X,
            Y = segment.End.Y - segment.Begin.Y
        });
    }

    public static bool IsVectorInSegment(Vector vector, Segment segment)
    {
        var Begin = segment.Begin;
        var End = segment.End;
        if (vector.X < Math.Min(Begin.X, End.X) || vector.X > Math.Max(Begin.X, End.X) ||
            vector.Y < Math.Min(Begin.Y, End.Y) || vector.Y > Math.Max(Begin.Y, End.Y))
        {
            return false;
        }

        var crossLeft = (End.X - Begin.X) * (vector.Y - Begin.Y);
        var crossRight = (End.Y - Begin.Y) * (vector.X - Begin.X);
        return crossLeft == crossRight;
    }

    public static Vector Add(Vector first, Vector second)
    {
        return new Vector
        {
            X = first.X + second.X,
            Y = first.Y + second.Y
        };
    }
}

public class Segment
{
    public Vector Begin;
    public Vector End;

    public double GetLength() => Geometry.GetLength(this);
    public bool Contains(Vector vec) => Geometry.IsVectorInSegment(vec, this);
}
