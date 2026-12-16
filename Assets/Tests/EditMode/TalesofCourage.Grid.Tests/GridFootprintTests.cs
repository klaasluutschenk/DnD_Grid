using System;
using NUnit.Framework;
using UnityEngine;

public class GridFootprintTests
{
    #region Footprint Coordinates

    [TestCase(1, 1, 1)]
    [TestCase(2, 2, 4)]
    [TestCase(3, 3, 9)]
    [TestCase(3, 2, 6)]
    [TestCase(2, 3, 6)]
    public void GetFootprintCoordinates_ReturnsCorrectTileCount(
        int width, int height, int expectedCount)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        var coordinates = grid.GetFootprintCoordinates(
            new Vector2Int(2, 2), width, height);

        Assert.That(coordinates.Count, Is.EqualTo(expectedCount));
    }

    [Test]
    public void GetFootprintCoordinates_UsesTopLeftAnchor()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        var coordinates = grid.GetFootprintCoordinates(
            new Vector2Int(2, 2), 3, 2);

        Vector2Int[] expected =
        {
            new Vector2Int(2, 2),
            new Vector2Int(3, 2),
            new Vector2Int(4, 2),
            new Vector2Int(2, 1),
            new Vector2Int(3, 1),
            new Vector2Int(4, 1)
        };

        Assert.That(coordinates, Is.EquivalentTo(expected));
    }

    [Test]
    public void GetFootprintCoordinates_IncludesOutOfBoundsCoordinates()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        var coordinates = grid.GetFootprintCoordinates(
            Vector2Int.zero, 2, 2);

        Vector2Int[] expected =
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(1, -1)
        };

        Assert.That(coordinates, Is.EquivalentTo(expected));
    }

    [TestCase(0, 1)]
    [TestCase(1, 0)]
    [TestCase(-1, 1)]
    [TestCase(1, -1)]
    public void GetFootprintCoordinates_InvalidDimensions_ThrowsException(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            grid.GetFootprintCoordinates(
                new Vector2Int(2, 2), width, height);
        });
    }

    #endregion

    #region Footprint Validation

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(3, 2)]
    [TestCase(2, 3)]
    public void IsFootprintValid_WalkableTerrain_ReturnsTrue(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.IsFootprintValid(
                new Vector2Int(2, 2), width, height),
            Is.True);
    }

    [TestCase(0, 1)]
    [TestCase(1, 0)]
    [TestCase(-1, 1)]
    [TestCase(1, -1)]
    public void IsFootprintValid_InvalidDimensions_ReturnsFalse(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.IsFootprintValid(
                new Vector2Int(2, 2), width, height),
            Is.False);
    }

    [TestCase(-1, 2, 1, 1)]
    [TestCase(2, 5, 1, 1)]
    [TestCase(4, 2, 2, 2)]
    [TestCase(2, 0, 2, 2)]
    [TestCase(2, 2, 4, 4)]
    public void IsFootprintValid_OutOfBounds_ReturnsFalse(
        int x, int y, int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.IsFootprintValid(
                new Vector2Int(x, y), width, height),
            Is.False);
    }

    [Test]
    public void IsFootprintValid_ExactGridDimensions_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.IsFootprintValid(
                new Vector2Int(0, 4), 5, 5),
            Is.True);
    }

    [TestCase(2, 2)]
    [TestCase(3, 2)]
    [TestCase(2, 1)]
    [TestCase(3, 1)]
    public void IsFootprintValid_InaccessibleInternalTile_ReturnsFalse(
        int x, int y)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        grid.GetTile(new Vector2Int(x, y)).IsWalkable = false;

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.False);
    }

    [Test]
    public void IsFootprintValid_InaccessibleExternalTile_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        grid.GetTile(new Vector2Int(4, 2)).IsWalkable = false;

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.True);
    }

    [Test]
    public void IsFootprintValid_RestoredTerrain_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridTile tile = grid.GetTile(new Vector2Int(3, 1));

        tile.IsWalkable = false;

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.False);

        tile.IsWalkable = true;

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.True);
    }

    #endregion

    #region Wall Validation

    [TestCase(2, 2, 3, 2)]
    [TestCase(2, 1, 3, 1)]
    [TestCase(2, 2, 2, 1)]
    [TestCase(3, 2, 3, 1)]
    public void IsFootprintValid_InternalWall_ReturnsFalse(
        int fromX, int fromY, int toX, int toY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        grid.SetWall(
            new Vector2Int(fromX, fromY),
            new Vector2Int(toX, toY),
            true);

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.False);
    }

    [TestCase(2, 2, 1, 2)]
    [TestCase(3, 2, 4, 2)]
    [TestCase(2, 2, 2, 3)]
    [TestCase(2, 1, 2, 0)]
    public void IsFootprintValid_ExternalWall_ReturnsTrue(
        int fromX, int fromY, int toX, int toY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        grid.SetWall(
            new Vector2Int(fromX, fromY),
            new Vector2Int(toX, toY),
            true);

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.True);
    }

    [Test]
    public void IsFootprintValid_RemovedInternalWall_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Vector2Int from = new Vector2Int(2, 2);
        Vector2Int to = new Vector2Int(3, 2);

        grid.SetWall(from, to, true);

        Assert.That(
            grid.IsFootprintValid(from, 2, 2),
            Is.False);

        grid.SetWall(from, to, false);

        Assert.That(
            grid.IsFootprintValid(from, 2, 2),
            Is.True);
    }

    #endregion

    #region Responsibility Separation

    [Test]
    public void IsFootprintValid_IgnoresOccupancy()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(1, 1);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(3, 1)),
            Is.True);

        Assert.That(
            grid.IsFootprintValid(new Vector2Int(2, 2), 2, 2),
            Is.True);
    }

    #endregion
}