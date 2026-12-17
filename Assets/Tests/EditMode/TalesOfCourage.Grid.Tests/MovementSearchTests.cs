using NUnit.Framework;
using UnityEngine;

public class MovementSearchTests
{
    private BattlefieldGrid grid;

    [SetUp]
    public void SetUp()
    {
        grid = new BattlefieldGrid(15, 15);
    }

    private GridOccupant PlaceOccupant(
        int width,
        int height,
        Vector2Int anchor)
    {
        GridOccupant occupant = new GridOccupant(width, height);

        Assert.IsTrue(grid.TryPlaceOccupant(occupant, anchor));

        return occupant;
    }

    [TestCase(0, 1)]
    [TestCase(1, 5)]
    [TestCase(2, 13)]
    [TestCase(3, 25)]
    [TestCase(6, 85)]
    public void CalculateDistances_OpenGrid(
        int movement, int expectedCount)
    {
        Vector2Int start = new Vector2Int(7, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, movement);

        Assert.AreEqual(expectedCount, distances.Count);

        foreach (var position in distances)
        {
            Vector2Int difference = position.Key - start;

            int expectedDistance =
                Mathf.Abs(difference.x) +
                Mathf.Abs(difference.y);

            Assert.AreEqual(
                expectedDistance, position.Value);

            Assert.LessOrEqual(position.Value, movement);
        }
    }

    [Test]
    public void CalculateDistances_GridCorner()
    {
        GridOccupant occupant = PlaceOccupant(
            1, 1, Vector2Int.zero);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 1);

        Assert.AreEqual(3, distances.Count);
    }

    [Test]
    public void CalculateDistances_WallRequiresDetour()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.SetWall(start, target, true);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 3);

        Assert.IsTrue(distances.ContainsKey(target));
        Assert.AreEqual(3, distances[target]);
    }

    [Test]
    public void CalculateDistances_DetourExceedsMovement()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.SetWall(start, target, true);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 2);

        Assert.IsFalse(distances.ContainsKey(target));
    }

    [Test]
    public void CalculateDistances_InaccessibleTerrain()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int obstacle = new Vector2Int(8, 7);
        Vector2Int target = new Vector2Int(9, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.GetTile(obstacle).IsWalkable = false;

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 4);

        Assert.IsFalse(distances.ContainsKey(obstacle));
        Assert.AreEqual(4, distances[target]);
    }

    [Test]
    public void CalculateDistances_ThroughAlly()
    {
        grid = new BattlefieldGrid(5, 1);

        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(0, 0));

        Vector2Int allyPosition = new Vector2Int(1, 0);

        GridOccupant ally = PlaceOccupant(
            1, 1, allyPosition);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 3,
            other => other == ally);

        Assert.AreEqual(4, distances.Count);

        Assert.AreEqual(1, distances[allyPosition]);
        Assert.AreEqual(3, distances[new Vector2Int(3, 0)]);

        Assert.IsFalse(grid.CanPlaceOccupant(
            occupant, allyPosition));
    }

    [Test]
    public void CalculateDistances_EnemyBlocksCorridor()
    {
        grid = new BattlefieldGrid(5, 1);

        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(0, 0));

        PlaceOccupant(1, 1, new Vector2Int(2, 0));

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 6);

        Assert.AreEqual(2, distances.Count);

        Assert.IsFalse(distances.ContainsKey(
            new Vector2Int(2, 0)));

        Assert.IsFalse(distances.ContainsKey(
            new Vector2Int(3, 0)));
    }

    [TestCase(2, 2)]
    [TestCase(3, 3)]
    public void CalculateDistances_OpenGridLargeOccupant(
        int width, int height)
    {
        GridOccupant occupant = PlaceOccupant(
            width, height, new Vector2Int(7, 7));

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 2);

        Assert.AreEqual(13, distances.Count);
    }

    [Test]
    public void CalculateDistances_LargeOccupantBlockedByCorridor()
    {
        grid = new BattlefieldGrid(6, 3);

        Vector2Int start = new Vector2Int(0, 2);
        Vector2Int target = new Vector2Int(3, 2);

        GridOccupant occupant = PlaceOccupant(2, 2, start);

        grid.GetTile(new Vector2Int(2, 2)).IsWalkable = false;
        grid.GetTile(new Vector2Int(2, 0)).IsWalkable = false;

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 10);

        Assert.IsTrue(grid.CanPlaceOccupant(occupant, target));

        Assert.IsFalse(distances.ContainsKey(target));
    }

    [Test]
    public void CalculateDistances_UnplacedOccupant()
    {
        GridOccupant occupant = new GridOccupant(1, 1);

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, 6);

        Assert.AreEqual(0, distances.Count);
    }

    [Test]
    public void CalculateDistances_NegativeMovement()
    {
        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(7, 7));

        var distances = MovementCalculator.CalculateDistances(
            grid, occupant, -1);

        Assert.AreEqual(0, distances.Count);
    }

    [Test]
    public void CalculateDistances_DoesNotModifyOccupancy()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        MovementCalculator.CalculateDistances(
            grid, occupant, 6);

        Assert.AreEqual(start, occupant.Anchor.Value);
        Assert.AreSame(occupant, grid.GetTile(start).Occupant);
        Assert.IsNull(grid.GetTile(target).Occupant);
    }
}