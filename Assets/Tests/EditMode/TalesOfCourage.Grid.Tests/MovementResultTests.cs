using NUnit.Framework;
using UnityEngine;

public class MovementResultTests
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
    [TestCase(6, 85)]
    public void CalculateMovement_OpenGrid(
        int movement, int expectedCount)
    {
        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(7, 7));

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, movement);

        Assert.AreEqual(
            expectedCount, result.TraversalDistances.Count);

        Assert.AreEqual(
            expectedCount, result.ReachableDestinations.Count);

        Assert.IsEmpty(result.BlockedDestinations);
        Assert.IsEmpty(result.UnreachableDestinations);
    }

    [Test]
    public void CalculateMovement_AllyIsBlockedDestination()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int allyPosition = new Vector2Int(8, 7);
        Vector2Int destination = new Vector2Int(9, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);
        GridOccupant ally = PlaceOccupant(1, 1, allyPosition);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 2,
                other => other == ally);

        Assert.IsTrue(result.TraversalDistances.ContainsKey(
            allyPosition));

        CollectionAssert.Contains(
            result.BlockedDestinations, allyPosition);

        CollectionAssert.DoesNotContain(
            result.ReachableDestinations, allyPosition);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, allyPosition);

        CollectionAssert.Contains(
            result.ReachableDestinations, destination);
    }

    [Test]
    public void CalculateMovement_EnemyBlocksCorridor()
    {
        grid = new BattlefieldGrid(6, 1);

        GridOccupant occupant = PlaceOccupant(
            1, 1, Vector2Int.zero);

        PlaceOccupant(1, 1, new Vector2Int(2, 0));

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 4);

        Assert.AreEqual(2, result.ReachableDestinations.Count);
        Assert.AreEqual(1, result.BlockedDestinations.Count);
        Assert.AreEqual(2, result.UnreachableDestinations.Count);

        CollectionAssert.Contains(
            result.BlockedDestinations, new Vector2Int(2, 0));

        CollectionAssert.Contains(
            result.UnreachableDestinations, new Vector2Int(3, 0));

        CollectionAssert.Contains(
            result.UnreachableDestinations, new Vector2Int(4, 0));

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, new Vector2Int(5, 0));
    }

    [Test]
    public void CalculateMovement_WallBlocksDestination()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.SetWall(start, target, true);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1);

        CollectionAssert.Contains(
            result.UnreachableDestinations, target);

        Assert.AreEqual(4, result.ReachableDestinations.Count);
        Assert.AreEqual(1, result.UnreachableDestinations.Count);
        Assert.IsEmpty(result.BlockedDestinations);
    }

    [Test]
    public void CalculateMovement_WallDetourWithinRange()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.SetWall(start, target, true);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 3);

        CollectionAssert.Contains(
            result.ReachableDestinations, target);

        CollectionAssert.DoesNotContain(
            result.BlockedDestinations, target);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, target);

        Assert.AreEqual(3, result.TraversalDistances[target]);
    }

    [Test]
    public void CalculateMovement_InaccessibleTileNotClassified()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        grid.GetTile(target).IsWalkable = false;

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1);

        CollectionAssert.DoesNotContain(
            result.ReachableDestinations, target);

        CollectionAssert.DoesNotContain(
            result.BlockedDestinations, target);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, target);
    }

    [Test]
    public void CalculateMovement_LargeFootprintBlockedByTerrain()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(2, 2, start);

        grid.GetTile(new Vector2Int(9, 6)).IsWalkable = false;

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1);

        CollectionAssert.Contains(
            result.BlockedDestinations, target);

        CollectionAssert.DoesNotContain(
            result.ReachableDestinations, target);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, target);
    }

    [Test]
    public void CalculateMovement_LargeFootprintBlockedByAlly()
    {
        Vector2Int start = new Vector2Int(7, 7);
        Vector2Int target = new Vector2Int(8, 7);

        GridOccupant occupant = PlaceOccupant(2, 2, start);

        GridOccupant ally = PlaceOccupant(
            1, 1, new Vector2Int(9, 6));

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1,
                other => other == ally);

        Assert.IsTrue(result.TraversalDistances.ContainsKey(
            target));

        CollectionAssert.Contains(
            result.BlockedDestinations, target);

        CollectionAssert.DoesNotContain(
            result.ReachableDestinations, target);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, target);
    }

    [Test]
    public void CalculateMovement_LargeFootprintOutsideGrid()
    {
        Vector2Int start = new Vector2Int(13, 7);
        Vector2Int target = new Vector2Int(14, 7);

        GridOccupant occupant = PlaceOccupant(2, 2, start);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1);

        CollectionAssert.Contains(
            result.BlockedDestinations, target);

        CollectionAssert.DoesNotContain(
            result.ReachableDestinations, target);

        CollectionAssert.DoesNotContain(
            result.UnreachableDestinations, target);
    }

    [Test]
    public void CalculateMovement_DoesNotClassifyOutsideGrid()
    {
        GridOccupant occupant = PlaceOccupant(
            1, 1, Vector2Int.zero);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 1);

        Assert.AreEqual(3, result.ReachableDestinations.Count);
        Assert.IsEmpty(result.BlockedDestinations);
        Assert.IsEmpty(result.UnreachableDestinations);
    }

    [Test]
    public void CalculateMovement_DestinationsDoNotOverlap()
    {
        Vector2Int start = new Vector2Int(7, 7);

        GridOccupant occupant = PlaceOccupant(1, 1, start);

        PlaceOccupant(1, 1, new Vector2Int(8, 7));

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 3);

        foreach (Vector2Int coordinate in
            result.ReachableDestinations)
        {
            CollectionAssert.DoesNotContain(
                result.BlockedDestinations, coordinate);

            CollectionAssert.DoesNotContain(
                result.UnreachableDestinations, coordinate);
        }

        foreach (Vector2Int coordinate in
            result.UnreachableDestinations)
        {
            CollectionAssert.DoesNotContain(
                result.BlockedDestinations, coordinate);
        }

        Assert.AreEqual(
            25,
            result.ReachableDestinations.Count +
            result.UnreachableDestinations.Count +
            result.BlockedDestinations.Count);
    }

    [Test]
    public void CalculateMovement_UnplacedOccupant()
    {
        GridOccupant occupant = new GridOccupant(1, 1);

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid, occupant, 6);

        Assert.IsEmpty(result.TraversalDistances);
        Assert.IsEmpty(result.ReachableDestinations);
        Assert.IsEmpty(result.BlockedDestinations);
        Assert.IsEmpty(result.UnreachableDestinations);
    }
}