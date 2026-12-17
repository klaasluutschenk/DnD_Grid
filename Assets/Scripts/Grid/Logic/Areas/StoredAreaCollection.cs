using System;
using System.Collections.Generic;
using UnityEngine;

public class StoredAreaCollection
{
    private readonly BattlefieldGrid grid;
    private readonly Color32[] palette;

    private readonly List<StoredArea> areas =
        new List<StoredArea>();

    private long nextId = 1;

    public IReadOnlyList<StoredArea> Areas { get; }

    public int SelectedColorIndex { get; private set; }

    public Color32 SelectedColor =>
        palette[SelectedColorIndex];

    public StoredAreaCollection(
        BattlefieldGrid grid,
        Color32[] palette)
    {
        this.grid = grid ??
            throw new ArgumentNullException(nameof(grid));

        if (palette == null || palette.Length == 0)
        {
            throw new ArgumentException(
                "At least one color is required.",
                nameof(palette));
        }

        this.palette = (Color32[])palette.Clone();

        Areas = areas.AsReadOnly();
    }

    public StoredArea AddArea(
        IEnumerable<Vector2Int> coordinates)
    {
        if (coordinates == null)
        {
            return null;
        }

        HashSet<Vector2Int> validCoordinates =
            new HashSet<Vector2Int>();

        foreach (Vector2Int coordinate in coordinates)
        {
            if (grid.IsInBounds(coordinate))
            {
                validCoordinates.Add(coordinate);
            }
        }

        if (validCoordinates.Count == 0)
        {
            return null;
        }

        StoredArea area = new StoredArea(
            nextId++,
            validCoordinates,
            SelectedColorIndex);

        areas.Add(area);

        return area;
    }

    public StoredArea GetAreaAt(Vector2Int coordinate)
    {
        for (int i = areas.Count - 1; i >= 0; i--)
        {
            if (areas[i].Contains(coordinate))
            {
                return areas[i];
            }
        }

        return null;
    }

    public StoredArea RemoveAreaAt(Vector2Int coordinate)
    {
        StoredArea area = GetAreaAt(coordinate);

        if (area != null)
        {
            areas.Remove(area);
        }

        return area;
    }

    public StoredArea CycleColorAt(
        Vector2Int coordinate,
        int direction)
    {
        if (direction == 0)
        {
            return null;
        }

        StoredArea area = GetAreaAt(coordinate);

        if (area == null)
        {
            return null;
        }

        int step = direction > 0 ? 1 : -1;

        int nextIndex = (
            area.ColorIndex + step + palette.Length
        ) % palette.Length;

        area.ColorIndex = nextIndex;

        SelectedColorIndex = nextIndex;

        return area;
    }

    public Color32 GetColor(StoredArea area)
    {
        return palette[area.ColorIndex];
    }

    public void Clear()
    {
        areas.Clear();
    }
}