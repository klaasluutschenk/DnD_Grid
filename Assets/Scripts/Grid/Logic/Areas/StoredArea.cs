using System.Collections.Generic;
using UnityEngine;

public class StoredArea
{
    private readonly HashSet<Vector2Int> coordinates;

    public long Id { get; }

    public int ColorIndex { get; internal set; }

    public IReadOnlyCollection<Vector2Int> Coordinates
    {
        get;
    }

    internal StoredArea(
        long id,
        HashSet<Vector2Int> coordinates,
        int colorIndex)
    {
        Id = id;
        ColorIndex = colorIndex;

        this.coordinates =
            new HashSet<Vector2Int>(coordinates);

        Coordinates =
            new List<Vector2Int>(
                this.coordinates).AsReadOnly();
    }

    public bool Contains(Vector2Int coordinate)
    {
        return coordinates.Contains(coordinate);
    }
}