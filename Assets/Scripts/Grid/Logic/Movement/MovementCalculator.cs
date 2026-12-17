using System;
using System.Collections.Generic;
using UnityEngine;

public static class MovementCalculator
{
    private static readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down,
        Vector2Int.left
    };

    public static Dictionary<Vector2Int, int> CalculateDistances(
    BattlefieldGrid grid,
    GridOccupant occupant,
    int movement,
    Func<GridOccupant, bool> canPassThrough = null)
    {
        Dictionary<Vector2Int, int> distances =
            new Dictionary<Vector2Int, int>();

        if (grid == null ||
            occupant == null ||
            !occupant.IsPlaced ||
            occupant.Grid != grid ||
            movement < 0)
        {
            return distances;
        }

        Vector2Int start = occupant.Anchor.Value;

        if (!CanTraversePosition(
            grid, occupant, start, canPassThrough))
        {
            return distances;
        }

        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        distances.Add(start, 0);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            int distance = distances[current];

            if (distance >= movement)
            {
                continue;
            }

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (distances.ContainsKey(next))
                {
                    continue;
                }

                if (!CanTraverseStep(
                    grid,
                    occupant,
                    current,
                    next,
                    canPassThrough))
                {
                    continue;
                }

                distances.Add(next, distance + 1);
                queue.Enqueue(next);
            }
        }

        return distances;
    }

    public static bool CanTraverseStep(
        BattlefieldGrid grid,
        GridOccupant occupant,
        Vector2Int from,
        Vector2Int to,
        Func<GridOccupant, bool> canPassThrough = null)
    {
        if (grid == null ||
            occupant == null ||
            !occupant.IsPlaced ||
            occupant.Grid != grid)
        {
            return false;
        }

        if (!grid.IsValidConnection(from, to))
        {
            return false;
        }

        if (!CanTraversePosition(
            grid, occupant, from, canPassThrough))
        {
            return false;
        }

        if (!CanTraversePosition(
            grid, occupant, to, canPassThrough))
        {
            return false;
        }

        Vector2Int direction = to - from;

        return AreLeadingEdgesConnected(
            grid, occupant, from, direction);
    }

    private static bool CanTraversePosition(
        BattlefieldGrid grid,
        GridOccupant occupant,
        Vector2Int anchor,
        Func<GridOccupant, bool> canPassThrough)
    {
        if (!grid.IsFootprintValid(
            anchor, occupant.Width, occupant.Height))
        {
            return false;
        }

        for (int y = 0; y < occupant.Height; y++)
        {
            for (int x = 0; x < occupant.Width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                GridTile tile = grid.GetTile(coordinates);

                GridOccupant other = tile.Occupant;

                if (other == null || other == occupant)
                {
                    continue;
                }

                if (canPassThrough == null ||
                    !canPassThrough(other))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static bool AreLeadingEdgesConnected(
        BattlefieldGrid grid,
        GridOccupant occupant,
        Vector2Int anchor,
        Vector2Int direction)
    {
        if (direction.x != 0)
        {
            int x = direction.x > 0
                ? occupant.Width - 1
                : 0;

            for (int y = 0; y < occupant.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                if (!grid.IsConnected(
                    coordinates,
                    coordinates + direction))
                {
                    return false;
                }
            }
        }
        else
        {
            int y = direction.y > 0
                ? 0
                : occupant.Height - 1;

            for (int x = 0; x < occupant.Width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                if (!grid.IsConnected(
                    coordinates,
                    coordinates + direction))
                {
                    return false;
                }
            }
        }

        return true;
    }
}