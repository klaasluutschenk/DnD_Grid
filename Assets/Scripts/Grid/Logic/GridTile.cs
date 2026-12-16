using UnityEngine;

public class GridTile
{
    public Vector2Int Coordinates { get; }

    public bool IsWalkable { get; set; } = true;

    public GridOccupant Occupant { get; internal set; }
    public bool IsOccupied => Occupant != null;

    public GridTile(Vector2Int coordinates)
    {
        Coordinates = coordinates;
    }
}
