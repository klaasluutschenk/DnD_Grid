using NUnit.Framework;
using UnityEngine;

public class MovementTraversalTests
{
    private BattlefieldGrid grid;

    [SetUp]
    public void SetUp()
    {
        grid = new BattlefieldGrid(7, 7);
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

    [TestCase(1, 0)]
    [TestCase(-1, 0)]
    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void CanTraverse_EmptyCardinalStep(
        int x, int y)
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = from + new Vector2Int(x, y);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [TestCase(0, 0)]
    [TestCase(1, 1)]
    [TestCase(2, 0)]
    public void CannotTraverse_InvalidStep(
        int x, int y)
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = from + new Vector2Int(x, y);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CannotTraverse_Wall()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        grid.SetWall(from, to, true);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CannotTraverse_InaccessibleTile()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        grid.GetTile(to).IsWalkable = false;

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CanTraverse_AllyButCannotLand()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);
        GridOccupant ally = PlaceOccupant(1, 1, to);

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to,
            other => other == ally));

        Assert.IsFalse(grid.CanPlaceOccupant(occupant, to));
    }

    [Test]
    public void CannotTraverse_Enemy()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        PlaceOccupant(1, 1, to);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to,
            other => false));
    }

    [Test]
    public void CannotTraverse_OccupantWithoutPermission()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        PlaceOccupant(1, 1, to);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [TestCase(2, 2)]
    [TestCase(3, 3)]
    public void CanTraverse_LargeFootprintOverlappingItself(
        int width, int height)
    {
        Vector2Int from = new Vector2Int(2, 4);
        Vector2Int to = new Vector2Int(3, 4);

        GridOccupant occupant = PlaceOccupant(
            width, height, from);

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CanTraverse_LargeFootprintOverlappingAlly()
    {
        Vector2Int from = new Vector2Int(2, 4);
        Vector2Int to = new Vector2Int(3, 4);

        GridOccupant occupant = PlaceOccupant(2, 2, from);

        GridOccupant ally = PlaceOccupant(
            1, 1, new Vector2Int(4, 3));

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to,
            other => other == ally));

        Assert.IsFalse(grid.CanPlaceOccupant(occupant, to));
    }

    [Test]
    public void CannotTraverse_LargeFootprintOverlappingEnemy()
    {
        Vector2Int from = new Vector2Int(2, 4);
        Vector2Int to = new Vector2Int(3, 4);

        GridOccupant occupant = PlaceOccupant(2, 2, from);

        PlaceOccupant(1, 1, new Vector2Int(4, 3));

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CannotTraverse_FootprintOutsideGrid()
    {
        Vector2Int from = new Vector2Int(5, 4);
        Vector2Int to = new Vector2Int(6, 4);

        GridOccupant occupant = PlaceOccupant(2, 2, from);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [Test]
    public void CannotTraverse_InternalDestinationWall()
    {
        Vector2Int from = new Vector2Int(2, 4);
        Vector2Int to = new Vector2Int(3, 4);

        GridOccupant occupant = PlaceOccupant(2, 2, from);

        grid.SetWall(
            new Vector2Int(4, 4),
            new Vector2Int(4, 3),
            true);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));
    }

    [TestCase(1)]
    [TestCase(-1)]
    public void CannotTraverse_BlockedHorizontalLeadingEdge(
        int directionX)
    {
        Vector2Int from = new Vector2Int(3, 4);
        Vector2Int direction = new Vector2Int(directionX, 0);

        GridOccupant occupant = PlaceOccupant(1, 3, from);

        Vector2Int edge = new Vector2Int(3, 2);

        grid.SetWall(edge, edge + direction, true);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, from + direction));
    }

    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void CannotTraverse_BlockedVerticalLeadingEdge(
        int directionX, int directionY)
    {
        Vector2Int from = new Vector2Int(2, 3);

        Vector2Int direction = new Vector2Int(
            directionX, directionY);

        GridOccupant occupant = PlaceOccupant(3, 1, from);

        Vector2Int edge = new Vector2Int(4, 3);

        grid.SetWall(edge, edge + direction, true);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid, occupant, from, from + direction));
    }

    [Test]
    public void CannotTraverse_UnplacedOccupant()
    {
        GridOccupant occupant = new GridOccupant(1, 1);

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            grid,
            occupant,
            new Vector2Int(3, 3),
            new Vector2Int(4, 3)));
    }

    [Test]
    public void CannotTraverse_OccupantFromAnotherGrid()
    {
        BattlefieldGrid otherGrid = new BattlefieldGrid(7, 7);

        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(3, 3));

        Assert.IsFalse(MovementCalculator.CanTraverseStep(
            otherGrid,
            occupant,
            new Vector2Int(3, 3),
            new Vector2Int(4, 3)));
    }

    [Test]
    public void CanTraverse_HypotheticalPosition()
    {
        GridOccupant occupant = PlaceOccupant(
            1, 1, new Vector2Int(1, 1));

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid,
            occupant,
            new Vector2Int(4, 4),
            new Vector2Int(5, 4)));
    }

    [Test]
    public void Traversal_DoesNotModifyOccupancy()
    {
        Vector2Int from = new Vector2Int(3, 3);
        Vector2Int to = new Vector2Int(4, 3);

        GridOccupant occupant = PlaceOccupant(1, 1, from);

        Assert.IsTrue(MovementCalculator.CanTraverseStep(
            grid, occupant, from, to));

        Assert.AreEqual(from, occupant.Anchor.Value);
        Assert.AreSame(occupant, grid.GetTile(from).Occupant);
        Assert.IsNull(grid.GetTile(to).Occupant);
    }
}