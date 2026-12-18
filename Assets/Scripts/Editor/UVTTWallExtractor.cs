using System.Collections.Generic;

public static class UVTTWallExtractor
{
    public static List<GridGeometrySegment> Extract(UVTTData data)
    {
        UVTTValidator.Validate(data);

        List<GridGeometrySegment> segments = new();

        int mapHeight = (int)data.Resolution.MapSize.Y;

        foreach (UVTTPoint[] path in data.LineOfSight)
        {
            GridGeometryPoint start =
                UVTTCoordinateConverter.ToGridPoint(
                    path[0], mapHeight);

            for (int i = 1; i < path.Length; i++)
            {
                GridGeometryPoint end =
                    UVTTCoordinateConverter.ToGridPoint(
                        path[i], mapHeight);

                if (start.X != end.X || start.Y != end.Y)
                {
                    segments.Add(
                        new GridGeometrySegment(start, end));
                }

                start = end;
            }
        }

        return segments;
    }
}