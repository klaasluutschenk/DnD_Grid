using System.Collections.Generic;
using UnityEngine;

public static class UVTTGridGenerator
{
    public static BattlefieldGrid Generate(
        int width,
        int height,
        IReadOnlyList<GridGeometrySegment> wallSegments)
    {
        BattlefieldGrid grid =
            new BattlefieldGrid(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);

                if (x + 1 < width)
                {
                    CheckConnection(
                        grid,
                        coordinates,
                        coordinates + Vector2Int.right,
                        wallSegments);
                }

                if (y + 1 < height)
                {
                    CheckConnection(
                        grid,
                        coordinates,
                        coordinates + Vector2Int.up,
                        wallSegments);
                }
            }
        }

        return grid;
    }

    private static void CheckConnection(
        BattlefieldGrid grid,
        Vector2Int from,
        Vector2Int to,
        IReadOnlyList<GridGeometrySegment> wallSegments)
    {
        GridGeometryPoint start =
            new GridGeometryPoint(from.x + 0.5, from.y + 0.5);

        GridGeometryPoint end =
            new GridGeometryPoint(to.x + 0.5, to.y + 0.5);

        foreach (GridGeometrySegment wall in wallSegments)
        {
            if (SegmentIntersection.Intersects(
                start,
                end,
                wall.Start,
                wall.End))
            {
                grid.SetWall(from, to, true);
                return;
            }
        }
    }
}