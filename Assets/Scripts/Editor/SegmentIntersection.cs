using System;

public static class SegmentIntersection
{
    private const double Epsilon = 1e-8;

    public static bool Intersects(
        GridGeometryPoint a,
        GridGeometryPoint b,
        GridGeometryPoint c,
        GridGeometryPoint d)
    {
        if (IsZeroLength(a, b) || IsZeroLength(c, d))
        {
            return false;
        }

        int o1 = GetOrientation(a, b, c);
        int o2 = GetOrientation(a, b, d);
        int o3 = GetOrientation(c, d, a);
        int o4 = GetOrientation(c, d, b);

        // General intersection.
        if (o1 * o2 < 0 && o3 * o4 < 0)
        {
            return true;
        }

        // Endpoint contact or collinear overlap.
        if (o1 == 0 && IsWithinBounds(a, b, c))
        {
            return true;
        }

        if (o2 == 0 && IsWithinBounds(a, b, d))
        {
            return true;
        }

        if (o3 == 0 && IsWithinBounds(c, d, a))
        {
            return true;
        }

        if (o4 == 0 && IsWithinBounds(c, d, b))
        {
            return true;
        }

        return false;
    }

    private static int GetOrientation(
        GridGeometryPoint a,
        GridGeometryPoint b,
        GridGeometryPoint c)
    {
        double dx = b.X - a.X;
        double dy = b.Y - a.Y;

        double crossProduct =
            dx * (c.Y - a.Y) -
            dy * (c.X - a.X);

        double segmentLength = Math.Sqrt(dx * dx + dy * dy);

        if (Math.Abs(crossProduct) <= Epsilon * segmentLength)
        {
            return 0;
        }

        return crossProduct > 0 ? 1 : -1;
    }

    private static bool IsWithinBounds(
        GridGeometryPoint a,
        GridGeometryPoint b,
        GridGeometryPoint point)
    {
        return
            point.X >= Math.Min(a.X, b.X) - Epsilon &&
            point.X <= Math.Max(a.X, b.X) + Epsilon &&
            point.Y >= Math.Min(a.Y, b.Y) - Epsilon &&
            point.Y <= Math.Max(a.Y, b.Y) + Epsilon;
    }

    private static bool IsZeroLength(
        GridGeometryPoint a,
        GridGeometryPoint b)
    {
        return a.X == b.X && a.Y == b.Y;
    }
}