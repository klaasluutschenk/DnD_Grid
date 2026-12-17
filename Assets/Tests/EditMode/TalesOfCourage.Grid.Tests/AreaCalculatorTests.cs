using NUnit.Framework;
using UnityEngine;

public class AreaCalculatorTests
{
    private BattlefieldGrid grid;

    [SetUp]
    public void SetUp()
    {
        grid = new BattlefieldGrid(9, 9);
    }

    [TestCase(0, 1)]
    [TestCase(1, 5)]
    [TestCase(2, 13)]
    [TestCase(3, 25)]
    [TestCase(4, 41)]
    public void Radius_ReturnsCorrectTileCount(
        int radius,
        int expectedCount)
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(4, 4), radius);

        Assert.AreEqual(expectedCount, result.Count);
        Assert.Contains(new Vector2Int(4, 4), result);
    }

    [Test]
    public void Radius_UsesManhattanDistance()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(4, 4), 2);

        Assert.Contains(new Vector2Int(5, 5), result);
        Assert.Contains(new Vector2Int(6, 4), result);

        Assert.IsFalse(
            result.Contains(new Vector2Int(6, 5)));

        Assert.IsFalse(
            result.Contains(new Vector2Int(6, 6)));
    }

    [Test]
    public void Radius_ClipsAtGridCorner()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, Vector2Int.zero, 2);

        Assert.AreEqual(6, result.Count);

        Assert.IsTrue(
            result.TrueForAll(grid.IsInBounds));
    }

    [Test]
    public void Radius_ClipsAtGridEdge()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(0, 4), 2);

        Assert.AreEqual(9, result.Count);
    }

    [Test]
    public void Radius_InvalidCenter_ReturnsEmpty()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(-1, 0), 2);

        Assert.IsEmpty(result);
    }

    [Test]
    public void Radius_NegativeRadius_ReturnsEmpty()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(4, 4), -1);

        Assert.IsEmpty(result);
    }

    [Test]
    public void Radius_LargerThanGrid_ReturnsEntireGrid()
    {
        var result = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(4, 4), 100);

        Assert.AreEqual(81, result.Count);
    }

    [TestCase(2, 2, 4, 5)]
    [TestCase(4, 5, 2, 2)]
    [TestCase(2, 5, 4, 2)]
    [TestCase(4, 2, 2, 5)]
    public void Rectangle_DragDirectionDoesNotMatter(
        int startX,
        int startY,
        int endX,
        int endY)
    {
        var result = AreaCalculator.CalculateRectangle(
            grid,
            new Vector2Int(startX, startY),
            new Vector2Int(endX, endY));

        Assert.AreEqual(12, result.Count);

        Assert.Contains(new Vector2Int(2, 2), result);
        Assert.Contains(new Vector2Int(4, 5), result);
    }

    [TestCase(2, 2, 5, 2, 4)]
    [TestCase(2, 2, 2, 5, 4)]
    [TestCase(2, 2, 2, 2, 1)]
    public void Rectangle_SupportsRowsColumnsAndSingleTiles(
        int startX,
        int startY,
        int endX,
        int endY,
        int expectedCount)
    {
        var result = AreaCalculator.CalculateRectangle(
            grid,
            new Vector2Int(startX, startY),
            new Vector2Int(endX, endY));

        Assert.AreEqual(expectedCount, result.Count);
    }

    [Test]
    public void Rectangle_ClipsToGridBounds()
    {
        var result = AreaCalculator.CalculateRectangle(
            grid,
            new Vector2Int(-2, -2),
            new Vector2Int(2, 2));

        Assert.AreEqual(9, result.Count);

        Assert.IsTrue(
            result.TrueForAll(grid.IsInBounds));
    }

    [Test]
    public void Rectangle_EntirelyOutsideGrid_ReturnsEmpty()
    {
        var result = AreaCalculator.CalculateRectangle(
            grid,
            new Vector2Int(-5, -5),
            new Vector2Int(-2, -2));

        Assert.IsEmpty(result);
    }

    [Test]
    public void NullGrid_ReturnsEmpty()
    {
        Assert.IsEmpty(
            AreaCalculator.CalculateRadius(
                null, Vector2Int.zero, 1));

        Assert.IsEmpty(
            AreaCalculator.CalculateRectangle(
                null, Vector2Int.zero, Vector2Int.one));
    }
}