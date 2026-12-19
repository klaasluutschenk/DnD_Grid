using System;
using UnityEngine;

[Serializable]
public struct GridWall
{
    [SerializeField] private Vector2Int from;
    [SerializeField] private Vector2Int to;

    public Vector2Int From => from;
    public Vector2Int To => to;

    public GridWall(Vector2Int from, Vector2Int to)
    {
        Vector2Int difference = to - from;

        // Only cardinally adjacent tiles are allowed.
        if (Math.Abs(difference.x) + Math.Abs(difference.y) != 1)
        {
            throw new ArgumentException(
                "A wall must connect two cardinally adjacent tiles.");
        }

        // Normalize the direction of the connection.
        if (difference.x < 0 || difference.y < 0)
        {
            this.from = to;
            this.to = from;
        }
        else
        {
            this.from = from;
            this.to = to;
        }
    }
}