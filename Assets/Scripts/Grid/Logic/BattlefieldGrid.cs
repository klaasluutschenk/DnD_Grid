using System;
using UnityEngine;
using System.Collections.Generic;

public class BattlefieldGrid
{
    private readonly GridTile[,] tiles;

    public int Width { get; }
    public int Height { get; }

    public Vector2 Origin { get; }
    public float CellSize { get; }

    private readonly bool[,] verticalWalls;
    private readonly bool[,] horizontalWalls;

    public BattlefieldGrid(
        int width, 
        int height,
        float cellSize = 1f,
        Vector2? origin = null)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(width), "Grid width must be positive.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(height), "Grid height must be positive.");
        }

        if (cellSize <= 0f || float.IsNaN(cellSize) || float.IsInfinity(cellSize))
        {
            throw new ArgumentOutOfRangeException(nameof(cellSize));
        }


        Width = width;
        Height = height;
        CellSize = cellSize;

        Origin = origin ?? new Vector2(
        -Width * CellSize / 2f,
        -Height * CellSize / 2f);

        tiles = new GridTile[Width, Height];

        verticalWalls = new bool[Width - 1, Height];
        horizontalWalls = new bool[Width, Height - 1];

        GenerateTiles();
    }

    private void GenerateTiles()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                tiles[x, y] = new GridTile(new Vector2Int(x, y));
            }
        }
    }

    public bool IsInBounds(Vector2Int coordinates)
    {
        return coordinates.x >= 0
            && coordinates.x < Width
            && coordinates.y >= 0
            && coordinates.y < Height;
    }

    public GridTile GetTile(Vector2Int coordinates)
    {
        if (!IsInBounds(coordinates))
        {
            return null;
        }

        return tiles[coordinates.x, coordinates.y];
    }

    public GridTile GetTile(Vector2 worldPosition)
    {
        return GetTile(WorldToGrid(worldPosition));
    }

    public Vector2 GridToWorld(Vector2Int coordinates)
    {
        return Origin + new Vector2(
            (coordinates.x + 0.5f) * CellSize,
            (coordinates.y + 0.5f) * CellSize);
    }

    public Vector2Int WorldToGrid(Vector2 worldPosition)
    {
        Vector2 localPosition = worldPosition - Origin;

        return new Vector2Int(
            Mathf.FloorToInt(localPosition.x / CellSize),
            Mathf.FloorToInt(localPosition.y / CellSize));
    }

    public bool IsValidConnection(
    Vector2Int from, Vector2Int to)
    {
        if (!IsInBounds(from) || !IsInBounds(to))
        {
            return false;
        }

        Vector2Int difference = to - from;

        return Mathf.Abs(difference.x)
            + Mathf.Abs(difference.y) == 1;
    }

    public bool HasWall(Vector2Int from, Vector2Int to)
    {
        if (!IsValidConnection(from, to))
        {
            throw new ArgumentException(
                "Coordinates must form a valid connection.");
        }

        if (from.x != to.x)
        {
            int x = Mathf.Min(from.x, to.x);

            return verticalWalls[x, from.y];
        }

        int y = Mathf.Min(from.y, to.y);

        return horizontalWalls[from.x, y];
    }

    public void SetWall(
    Vector2Int from, Vector2Int to, bool blocked)
    {
        if (!IsValidConnection(from, to))
        {
            throw new ArgumentException(
                "Coordinates must form a valid connection.");
        }

        if (from.x != to.x)
        {
            int x = Mathf.Min(from.x, to.x);

            verticalWalls[x, from.y] = blocked;
        }
        else
        {
            int y = Mathf.Min(from.y, to.y);

            horizontalWalls[from.x, y] = blocked;
        }
    }

    public bool IsConnected(Vector2Int from, Vector2Int to)
    {
        if (!IsValidConnection(from, to))
        {
            return false;
        }

        return !HasWall(from, to);
    }

    public List<Vector2Int> GetFootprintCoordinates(
    Vector2Int anchor, int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        List<Vector2Int> coordinates =
            new List<Vector2Int>(width * height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                coordinates.Add(new Vector2Int(
                    anchor.x + x,
                    anchor.y - y));
            }
        }

        return coordinates;
    }

    public bool IsFootprintValid(
    Vector2Int anchor, int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            return false;
        }

        // Validate all Tiles.
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                GridTile tile = GetTile(coordinates);

                if (tile == null || !tile.IsWalkable)
                {
                    return false;
                }
            }
        }

        // Validate all internal connections.
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                if (x < width - 1)
                {
                    if (HasWall(coordinates,
                        coordinates + Vector2Int.right))
                    {
                        return false;
                    }
                }

                if (y < height - 1)
                {
                    if (HasWall(coordinates,
                        coordinates + Vector2Int.down))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    public bool CanPlaceOccupant(
    GridOccupant occupant, Vector2Int anchor)
    {
        if (occupant == null)
        {
            return false;
        }

        if (occupant.Grid != null && occupant.Grid != this)
        {
            return false;
        }

        if (!IsFootprintValid(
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

                GridTile tile = GetTile(coordinates);

                if (tile.IsOccupied && tile.Occupant != occupant)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public bool TryPlaceOccupant(
    GridOccupant occupant, Vector2Int anchor)
    {
        if (occupant == null || occupant.IsPlaced)
        {
            return false;
        }

        if (!CanPlaceOccupant(occupant, anchor))
        {
            return false;
        }

        AssignOccupancy(occupant, anchor);

        return true;
    }

    private void AssignOccupancy(
    GridOccupant occupant, Vector2Int anchor)
    {
        for (int y = 0; y < occupant.Height; y++)
        {
            for (int x = 0; x < occupant.Width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                GridTile tile = GetTile(coordinates);

                tile.Occupant = occupant;
            }
        }

        occupant.Anchor = anchor;
        occupant.Grid = this;
    }

    public bool TryRemoveOccupant(GridOccupant occupant)
    {
        if (occupant == null ||
            !occupant.IsPlaced ||
            occupant.Grid != this)
        {
            return false;
        }

        ClearOccupancy(occupant);

        return true;
    }

    private void ClearOccupancy(GridOccupant occupant)
    {
        Vector2Int anchor = occupant.Anchor.Value;

        for (int y = 0; y < occupant.Height; y++)
        {
            for (int x = 0; x < occupant.Width; x++)
            {
                Vector2Int coordinates = new Vector2Int(
                    anchor.x + x,
                    anchor.y - y);

                GridTile tile = GetTile(coordinates);

                if (tile.Occupant == occupant)
                {
                    tile.Occupant = null;
                }
            }
        }

        occupant.Anchor = null;
        occupant.Grid = null;
    }

    public bool TryMoveOccupant(
    GridOccupant occupant, Vector2Int destination)
    {
        if (occupant == null ||
            !occupant.IsPlaced ||
            occupant.Grid != this)
        {
            return false;
        }

        if (!CanPlaceOccupant(occupant, destination))
        {
            return false;
        }

        if (occupant.Anchor == destination)
        {
            return true;
        }

        ClearOccupancy(occupant);
        AssignOccupancy(occupant, destination);

        return true;
    }
}