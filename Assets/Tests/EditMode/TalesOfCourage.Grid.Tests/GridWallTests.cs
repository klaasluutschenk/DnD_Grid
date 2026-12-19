using System;
using NUnit.Framework;
using UnityEngine;

public class GridWallTests
{
    #region Construction

    [TestCase(2, 3, 3, 3, 2, 3, 3, 3)]
    [TestCase(3, 3, 2, 3, 2, 3, 3, 3)]
    [TestCase(2, 3, 2, 4, 2, 3, 2, 4)]
    [TestCase(2, 4, 2, 3, 2, 3, 2, 4)]
    public void Constructor_NormalizesConnection(
        int fromX, int fromY,
        int toX, int toY,
        int expectedFromX, int expectedFromY,
        int expectedToX, int expectedToY)
    {
        GridWall wall = new GridWall(
            new Vector2Int(fromX, fromY),
            new Vector2Int(toX, toY));

        Assert.That(wall.From, Is.EqualTo(
            new Vector2Int(expectedFromX, expectedFromY)));

        Assert.That(wall.To, Is.EqualTo(
            new Vector2Int(expectedToX, expectedToY)));
    }

    [TestCase(0, 0)]
    [TestCase(2, 0)]
    [TestCase(-2, 0)]
    [TestCase(0, 2)]
    [TestCase(0, -2)]
    [TestCase(1, 1)]
    [TestCase(-1, -1)]
    public void Constructor_InvalidConnection_ThrowsException(
        int offsetX, int offsetY)
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = from + new Vector2Int(offsetX, offsetY);

        Assert.Throws<ArgumentException>(() =>
        {
            new GridWall(from, to);
        });
    }

    #endregion

    #region Grid Compatibility

    [TestCase(0.5f)]
    [TestCase(1f)]
    [TestCase(2f)]
    public void Wall_IsIndependentOfCellSize(float cellSize)
    {
        BattlefieldGrid grid = new BattlefieldGrid(
            5, 5, cellSize);

        GridWall wall = new GridWall(
            new Vector2Int(2, 2),
            new Vector2Int(3, 2));

        grid.SetWall(wall.From, wall.To, true);

        Assert.That(grid.HasWall(wall.From, wall.To), Is.True);
        Assert.That(grid.HasWall(wall.To, wall.From), Is.True);
    }

    #endregion
}