using System;
using System.Collections.Generic;
using UnityEngine;

public static class AreaCalculator
{
    public static List<Vector2Int> CalculateRadius(
        BattlefieldGrid grid,
        Vector2Int center,
        int radius)
    {
        List<Vector2Int> coordinates =
            new List<Vector2Int>();

        if (grid == null ||
            !grid.IsInBounds(center) ||
            radius < 0)
        {
            return coordinates;
        }

        int minY = (int)Math.Max(
            0L, (long)center.y - radius);

        int maxY = (int)Math.Min(
            grid.Height - 1L, (long)center.y + radius);

        for (int y = minY; y <= maxY; y++)
        {
            int remaining = radius -
                Mathf.Abs(y - center.y);

            int minX = (int)Math.Max(
                0L, (long)center.x - remaining);

            int maxX = (int)Math.Min(
                grid.Width - 1L, (long)center.x + remaining);

            for (int x = minX; x <= maxX; x++)
            {
                coordinates.Add(new Vector2Int(x, y));
            }
        }

        return coordinates;
    }

    public static List<Vector2Int> CalculateRectangle(
        BattlefieldGrid grid,
        Vector2Int start,
        Vector2Int end)
    {
        List<Vector2Int> coordinates =
            new List<Vector2Int>();

        if (grid == null)
        {
            return coordinates;
        }

        int minX = Mathf.Max(
            0, Mathf.Min(start.x, end.x));

        int maxX = Mathf.Min(
            grid.Width - 1, Mathf.Max(start.x, end.x));

        int minY = Mathf.Max(
            0, Mathf.Min(start.y, end.y));

        int maxY = Mathf.Min(
            grid.Height - 1, Mathf.Max(start.y, end.y));

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                coordinates.Add(new Vector2Int(x, y));
            }
        }

        return coordinates;
    }
}