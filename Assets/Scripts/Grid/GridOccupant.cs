using System;
using UnityEngine;

public class GridOccupant
{
    public int Width { get; }
    public int Height { get; }

    public Vector2Int? Anchor { get; internal set; }

    public bool IsPlaced => Anchor.HasValue;

    public BattlefieldGrid Grid { get; internal set; }

    public GridOccupant(int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        Width = width;
        Height = height;
    }
}