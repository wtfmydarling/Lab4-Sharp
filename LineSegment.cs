/// A segment on a number line defined by two coordinates x and y.
public class LineSegment
{
    public double X { get; set; }
    public double Y { get; set; }

    public LineSegment(double x, double y)
    {
        X = x;
        Y = y;
    }

    // keep X <= Y, so the segment is always "normalized"
    public static LineSegment Normalize(LineSegment s)
    {
        return s.X <= s.Y ? new LineSegment(s.X, s.Y) : new LineSegment(s.Y, s.X);
    }

    public override string ToString()
    {
        return $"[{X}; {Y}]";
    }

    // ================= Task 6 =================

    /// Check if a number falls inside the segment.
    public bool Contains(double value)
    {
        return value >= X && value <= Y;
    }

    // ================= Task 7: operator overloads =================

    // length of the segment
    public static double operator !(LineSegment s)
    {
        return Math.Abs(s.Y - s.X);
    }

    // shift both borders by 1
    public static LineSegment operator ++(LineSegment s)
    {
        return new LineSegment(s.X + 1, s.Y + 1);
    }

    // int part of coordinate x
    public static explicit operator int(LineSegment s)
    {
        return (int)s.X;
    }

    // coordinate y
    public static implicit operator double(LineSegment s)
    {
        return s.Y;
    }

    // shift both borders by d (left- and right-hand)
    public static LineSegment operator +(LineSegment s, int d)
    {
        return new LineSegment(s.X + d, s.Y + d);
    }

    public static LineSegment operator +(int d, LineSegment s)
    {
        return new LineSegment(s.X + d, s.Y + d);
    }

    // check if an integer falls inside the segment
    public static bool operator <(LineSegment s, int value)
    {
        return s.Contains(value);
    }

    public static bool operator >(LineSegment s, int value)
    {
        return !s.Contains(value);
    }
}