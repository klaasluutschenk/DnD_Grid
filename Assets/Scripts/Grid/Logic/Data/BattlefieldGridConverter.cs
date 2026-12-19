using System;
using UnityEngine;

public static class BattlefieldGridConverter
{
    public static BattlefieldGrid CreateGrid(
        BattlefieldDefinition definition)
    {
        if (definition == null)
        {
            throw new ArgumentNullException(nameof(definition));
        }

        BattlefieldGrid grid = new BattlefieldGrid(
            definition.Width,
            definition.Height,
            definition.CellSize);

        // Apply walls.
        foreach (GridWall wall in definition.Walls)
        {
            if (!grid.IsValidConnection(wall.From, wall.To))
            {
                throw new ArgumentException(
                    $"Invalid wall: {wall.From} -> {wall.To}");
            }

            grid.SetWall(wall.From, wall.To, true);
        }

        // Apply unwalkable terrain.
        foreach (Vector2Int coordinates in definition.UnwalkableTiles)
        {
            if (!grid.IsInBounds(coordinates))
            {
                throw new ArgumentException(
                    $"Invalid unwalkable tile: {coordinates}");
            }

            grid.GetTile(coordinates).IsWalkable = false;
        }

        return grid;
    }
}