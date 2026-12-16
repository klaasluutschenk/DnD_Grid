using System;
using NUnit.Framework;
using UnityEngine;

public class BattlefieldGridTests
{
    #region Construction

    [TestCase(1, 1)]
    [TestCase(5, 5)]
    [TestCase(6, 5)]
    [TestCase(100, 50)]
    public void Constructor_CreatesCorrectDimensions(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(width, height);

        Assert.That(grid.Width, Is.EqualTo(width));
        Assert.That(grid.Height, Is.EqualTo(height));
        Assert.That(grid.CellSize, Is.EqualTo(1f));
    }

    [TestCase(0, 5)]
    [TestCase(5, 0)]
    [TestCase(-1, 5)]
    [TestCase(5, -1)]
    public void Constructor_InvalidDimensions_ThrowsException(
        int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            new BattlefieldGrid(width, height);
        });
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    [TestCase(float.NegativeInfinity)]
    public void Constructor_InvalidCellSize_ThrowsException(
        float cellSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            new BattlefieldGrid(5, 5, cellSize);
        });
    }

    [TestCase(5, 5, 1f, -2.5f, -2.5f)]
    [TestCase(6, 4, 1f, -3f, -2f)]
    [TestCase(5, 5, 2f, -5f, -5f)]
    public void Constructor_CreatesCenteredOrigin(
        int width, int height, float cellSize,
        float expectedX, float expectedY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(
            width, height, cellSize);

        Assert.That(grid.Origin, Is.EqualTo(
            new Vector2(expectedX, expectedY)));
    }

    [Test]
    public void Constructor_UsesCustomOriginAndCellSize()
    {
        Vector2 origin = new Vector2(2f, 3f);

        BattlefieldGrid grid = new BattlefieldGrid(
            5, 5, 2f, origin);

        Assert.That(grid.Origin, Is.EqualTo(origin));
        Assert.That(grid.CellSize, Is.EqualTo(2f));
    }

    [Test]
    public void Constructor_CreatesWalkableUnoccupiedTiles()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                GridTile tile = grid.GetTile(coordinates);

                Assert.That(tile, Is.Not.Null);
                Assert.That(tile.Coordinates, Is.EqualTo(coordinates));
                Assert.That(tile.IsWalkable, Is.True);
                Assert.That(tile.IsOccupied, Is.False);
                Assert.That(tile.Occupant, Is.Null);
            }
        }
    }

    #endregion

    #region Coordinates

    [TestCase(5, 5)]
    [TestCase(6, 5)]
    [TestCase(100, 50)]
    public void Coordinates_RoundTrip_ReturnsOriginalCoordinates(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(width, height);

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);

                Vector2 worldPosition =
                    grid.GridToWorld(coordinates);

                Vector2Int result =
                    grid.WorldToGrid(worldPosition);

                Assert.That(result, Is.EqualTo(coordinates),
                    $"Coordinate conversion failed at {coordinates}.");
            }
        }
    }

    [Test]
    public void Coordinates_CustomOriginAndCellSize_RoundTripSucceeds()
    {
        BattlefieldGrid grid = new BattlefieldGrid(
            5, 5, 2f, new Vector2(2f, 3f));

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);

                Vector2 worldPosition =
                    grid.GridToWorld(coordinates);

                Assert.That(
                    grid.WorldToGrid(worldPosition),
                    Is.EqualTo(coordinates));
            }
        }
    }

    [Test]
    public void GridToWorld_ReturnsTileCenter()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.GridToWorld(Vector2Int.zero),
            Is.EqualTo(new Vector2(-2f, -2f)));

        Assert.That(
            grid.GridToWorld(new Vector2Int(2, 2)),
            Is.EqualTo(Vector2.zero));

        Assert.That(
            grid.GridToWorld(new Vector2Int(4, 4)),
            Is.EqualTo(new Vector2(2f, 2f)));
    }

    [Test]
    public void GridToWorld_CustomGrid_ReturnsTileCenter()
    {
        BattlefieldGrid grid = new BattlefieldGrid(
            5, 5, 2f, new Vector2(2f, 3f));

        Assert.That(
            grid.GridToWorld(Vector2Int.zero),
            Is.EqualTo(new Vector2(3f, 4f)));

        Assert.That(
            grid.GridToWorld(new Vector2Int(4, 4)),
            Is.EqualTo(new Vector2(11f, 12f)));
    }

    [TestCase(-1, 0, false)]
    [TestCase(0, -1, false)]
    [TestCase(5, 0, false)]
    [TestCase(0, 5, false)]
    [TestCase(0, 0, true)]
    [TestCase(2, 2, true)]
    [TestCase(4, 4, true)]
    public void IsInBounds_ReturnsExpectedResult(
        int x, int y, bool expected)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.IsInBounds(new Vector2Int(x, y)),
            Is.EqualTo(expected));
    }

    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(5, 0)]
    [TestCase(0, 5)]
    public void GetTile_InvalidCoordinates_ReturnsNull(
        int x, int y)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.GetTile(new Vector2Int(x, y)),
            Is.Null);
    }

    [TestCase(-2.51f, 0f, false)]
    [TestCase(-2.5f, 0f, true)]
    [TestCase(2.49f, 0f, true)]
    [TestCase(2.5f, 0f, false)]
    [TestCase(0f, -2.51f, false)]
    [TestCase(0f, -2.5f, true)]
    [TestCase(0f, 2.49f, true)]
    [TestCase(0f, 2.5f, false)]
    public void GetTile_WorldBoundary_ReturnsExpectedResult(
        float x, float y, bool expected)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridTile tile = grid.GetTile(new Vector2(x, y));

        Assert.That(tile != null, Is.EqualTo(expected));
    }

    [Test]
    public void GetTile_WorldPositionAndCoordinates_ReturnSameTile()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int coordinates = new Vector2Int(2, 3);

        GridTile coordinateTile = grid.GetTile(coordinates);

        GridTile worldTile = grid.GetTile(
            grid.GridToWorld(coordinates));

        Assert.That(worldTile, Is.SameAs(coordinateTile));
    }

    #endregion

    #region Connectivity

    [TestCase(1, 0)]
    [TestCase(-1, 0)]
    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void IsConnected_AdjacentTiles_AreInitiallyConnected(
        int offsetX, int offsetY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = from + new Vector2Int(offsetX, offsetY);

        Assert.That(grid.IsConnected(from, to), Is.True);
        Assert.That(grid.IsConnected(to, from), Is.True);
        Assert.That(grid.HasWall(from, to), Is.False);
    }

    [TestCase(1, 0)]
    [TestCase(-1, 0)]
    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void SetWall_BlocksConnectionInBothDirections(
        int offsetX, int offsetY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = from + new Vector2Int(offsetX, offsetY);

        grid.SetWall(from, to, true);

        Assert.That(grid.HasWall(from, to), Is.True);
        Assert.That(grid.HasWall(to, from), Is.True);

        Assert.That(grid.IsConnected(from, to), Is.False);
        Assert.That(grid.IsConnected(to, from), Is.False);
    }

    [TestCase(1, 0)]
    [TestCase(0, 1)]
    public void SetWall_RemoveFromOppositeDirection_RestoresConnection(
        int offsetX, int offsetY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = from + new Vector2Int(offsetX, offsetY);

        grid.SetWall(from, to, true);
        grid.SetWall(to, from, false);

        Assert.That(grid.HasWall(from, to), Is.False);
        Assert.That(grid.HasWall(to, from), Is.False);

        Assert.That(grid.IsConnected(from, to), Is.True);
        Assert.That(grid.IsConnected(to, from), Is.True);
    }

    [Test]
    public void SetWall_DoesNotAffectOtherConnections()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int center = new Vector2Int(2, 2);

        grid.SetWall(center, center + Vector2Int.right, true);

        Assert.That(
            grid.IsConnected(center, center + Vector2Int.right),
            Is.False);

        Assert.That(
            grid.IsConnected(center, center + Vector2Int.left),
            Is.True);

        Assert.That(
            grid.IsConnected(center, center + Vector2Int.up),
            Is.True);

        Assert.That(
            grid.IsConnected(center, center + Vector2Int.down),
            Is.True);
    }

    [TestCase(2, 2, 3, 3)]
    [TestCase(2, 2, 2, 2)]
    [TestCase(2, 2, 4, 2)]
    [TestCase(0, 0, -1, 0)]
    [TestCase(-1, 0, 0, 0)]
    public void IsConnected_InvalidConnection_ReturnsFalse(
        int fromX, int fromY, int toX, int toY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(fromX, fromY);
        Vector2Int to = new Vector2Int(toX, toY);

        Assert.That(grid.IsValidConnection(from, to), Is.False);
        Assert.That(grid.IsConnected(from, to), Is.False);
    }

    [TestCase(2, 2, 3, 3)]
    [TestCase(2, 2, 2, 2)]
    [TestCase(2, 2, 4, 2)]
    [TestCase(0, 0, -1, 0)]
    public void HasWall_InvalidConnection_ThrowsException(
        int fromX, int fromY, int toX, int toY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(fromX, fromY);
        Vector2Int to = new Vector2Int(toX, toY);

        Assert.Throws<ArgumentException>(() =>
        {
            grid.HasWall(from, to);
        });
    }

    [TestCase(2, 2, 3, 3)]
    [TestCase(2, 2, 2, 2)]
    [TestCase(2, 2, 4, 2)]
    [TestCase(0, 0, -1, 0)]
    public void SetWall_InvalidConnection_ThrowsException(
        int fromX, int fromY, int toX, int toY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(fromX, fromY);
        Vector2Int to = new Vector2Int(toX, toY);

        Assert.Throws<ArgumentException>(() =>
        {
            grid.SetWall(from, to, true);
        });
    }

    [Test]
    public void IsConnected_IgnoresTerrainWalkability()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = new Vector2Int(3, 2);

        grid.GetTile(to).IsWalkable = false;

        Assert.That(grid.IsConnected(from, to), Is.True);
    }

    [Test]
    public void IsConnected_IgnoresOccupancy()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = new Vector2Int(3, 2);

        GridOccupant occupant = new GridOccupant(1, 1);

        Assert.That(
            grid.TryPlaceOccupant(occupant, to),
            Is.True);

        Assert.That(grid.IsConnected(from, to), Is.True);
    }

    #endregion
}