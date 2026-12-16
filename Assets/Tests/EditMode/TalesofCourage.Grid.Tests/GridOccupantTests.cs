using NUnit.Framework;
using UnityEngine;

public class GridOccupantTests
{
    #region Occupant State

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(3, 2)]
    [TestCase(2, 3)]
    public void Constructor_PreservesDimensions(int width, int height)
    {
        GridOccupant occupant = new GridOccupant(width, height);

        Assert.That(occupant.Width, Is.EqualTo(width));
        Assert.That(occupant.Height, Is.EqualTo(height));
    }

    [Test]
    public void NewOccupant_IsNotPlaced()
    {
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(occupant.IsPlaced, Is.False);
        Assert.That(occupant.Grid, Is.Null);
        Assert.That(occupant.Anchor, Is.Null);
    }

    #endregion

    #region Placement Validation

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(3, 2)]
    [TestCase(2, 3)]
    public void CanPlaceOccupant_ValidFootprint_ReturnsTrue(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(width, height);

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.True);
    }

    [Test]
    public void CanPlaceOccupant_NullOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.CanPlaceOccupant(null, new Vector2Int(2, 2)),
            Is.False);
    }

    [TestCase(0, 0)]
    [TestCase(4, 2)]
    [TestCase(-1, 2)]
    [TestCase(2, 5)]
    public void CanPlaceOccupant_OutOfBounds_ReturnsFalse(
        int x, int y)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(x, y)),
            Is.False);
    }

    [Test]
    public void CanPlaceOccupant_InaccessibleTerrain_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        grid.GetTile(new Vector2Int(3, 1)).IsWalkable = false;

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.False);
    }

    [Test]
    public void CanPlaceOccupant_InternalWall_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int anchor = new Vector2Int(2, 2);

        grid.SetWall(anchor, anchor + Vector2Int.right, true);

        Assert.That(
            grid.CanPlaceOccupant(occupant, anchor),
            Is.False);
    }

    [Test]
    public void CanPlaceOccupant_OtherOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Assert.That(
            grid.TryPlaceOccupant(other, new Vector2Int(3, 1)),
            Is.True);

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.False);
    }

    [Test]
    public void CanPlaceOccupant_SelfOverlap_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(1, 3)),
            Is.True);

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(2, 3)),
            Is.True);
    }

    [Test]
    public void CanPlaceOccupant_RestoredTerrainAndWalls_ReturnsTrue()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int anchor = new Vector2Int(2, 2);
        GridTile tile = grid.GetTile(new Vector2Int(3, 1));

        tile.IsWalkable = false;

        Assert.That(
            grid.CanPlaceOccupant(occupant, anchor),
            Is.False);

        tile.IsWalkable = true;

        grid.SetWall(anchor, anchor + Vector2Int.right, true);

        Assert.That(
            grid.CanPlaceOccupant(occupant, anchor),
            Is.False);

        grid.SetWall(anchor, anchor + Vector2Int.right, false);

        Assert.That(
            grid.CanPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(occupant.IsPlaced, Is.False);
    }

    [Test]
    public void CanPlaceOccupant_DoesNotModifyOccupancy()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.CanPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.True);

        Assert.That(occupant.IsPlaced, Is.False);
        Assert.That(occupant.Grid, Is.Null);
        Assert.That(occupant.Anchor, Is.Null);

        AssertGridIsEmpty(grid);
    }

    #endregion

    #region Placement

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(3, 2)]
    [TestCase(2, 3)]
    public void TryPlaceOccupant_ValidPlacement_AssignsOccupancy(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(width, height);

        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        AssertOccupantPlacement(grid, occupant, anchor);
    }

    [Test]
    public void TryPlaceOccupant_NullOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.TryPlaceOccupant(null, new Vector2Int(2, 2)),
            Is.False);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryPlaceOccupant_InvalidFootprint_LeavesGridUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, Vector2Int.zero),
            Is.False);

        Assert.That(occupant.IsPlaced, Is.False);
        Assert.That(occupant.Grid, Is.Null);
        Assert.That(occupant.Anchor, Is.Null);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryPlaceOccupant_BlockedTerrain_LeavesGridUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        grid.GetTile(new Vector2Int(3, 1)).IsWalkable = false;

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.False);

        Assert.That(occupant.IsPlaced, Is.False);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryPlaceOccupant_InternalWall_LeavesGridUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int anchor = new Vector2Int(2, 2);

        grid.SetWall(anchor, anchor + Vector2Int.right, true);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.False);

        Assert.That(occupant.IsPlaced, Is.False);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryPlaceOccupant_OverlappingOccupant_IsRejected()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Vector2Int otherAnchor = new Vector2Int(3, 1);

        Assert.That(
            grid.TryPlaceOccupant(other, otherAnchor),
            Is.True);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.False);

        Assert.That(occupant.IsPlaced, Is.False);

        AssertOccupantPlacement(grid, other, otherAnchor);
    }

    [Test]
    public void TryPlaceOccupant_AlreadyPlaced_IsRejected()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.False);

        AssertOccupantPlacement(grid, occupant, anchor);
    }

    #endregion

    #region Removal

    [TestCase(1, 1)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(3, 2)]
    public void TryRemoveOccupant_PlacedOccupant_ClearsOccupancy(
        int width, int height)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(width, height);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.True);

        Assert.That(
            grid.TryRemoveOccupant(occupant),
            Is.True);

        Assert.That(occupant.IsPlaced, Is.False);
        Assert.That(occupant.Grid, Is.Null);
        Assert.That(occupant.Anchor, Is.Null);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryRemoveOccupant_UnplacedOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.TryRemoveOccupant(occupant),
            Is.False);
    }

    [Test]
    public void TryRemoveOccupant_NullOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.TryRemoveOccupant(null),
            Is.False);
    }

    [Test]
    public void TryRemoveOccupant_DoesNotRemoveOtherOccupants()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Vector2Int otherAnchor = new Vector2Int(4, 4);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.True);

        Assert.That(
            grid.TryPlaceOccupant(other, otherAnchor),
            Is.True);

        Assert.That(
            grid.TryRemoveOccupant(occupant),
            Is.True);

        AssertOccupantPlacement(grid, other, otherAnchor);
    }

    [Test]
    public void TryPlaceOccupant_AfterRemoval_Succeeds()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int destination = new Vector2Int(3, 3);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(1, 2)),
            Is.True);

        Assert.That(
            grid.TryRemoveOccupant(occupant),
            Is.True);

        Assert.That(
            grid.TryPlaceOccupant(occupant, destination),
            Is.True);

        AssertOccupantPlacement(grid, occupant, destination);
    }

    #endregion

    #region Movement

    [TestCase(1, 0)]
    [TestCase(-1, 0)]
    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void TryMoveOccupant_OverlappingDestination_Succeeds(
        int offsetX, int offsetY)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int start = new Vector2Int(2, 2);
        Vector2Int destination =
            start + new Vector2Int(offsetX, offsetY);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        Assert.That(
            grid.TryMoveOccupant(occupant, destination),
            Is.True);

        AssertOccupantPlacement(grid, occupant, destination);
    }

    [Test]
    public void TryMoveOccupant_NonOverlappingDestination_Succeeds()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int destination = new Vector2Int(3, 4);

        Assert.That(
            grid.TryPlaceOccupant(
                occupant, new Vector2Int(0, 1)),
            Is.True);

        Assert.That(
            grid.TryMoveOccupant(occupant, destination),
            Is.True);

        AssertOccupantPlacement(grid, occupant, destination);
    }

    [Test]
    public void TryMoveOccupant_SamePosition_Succeeds()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            grid.TryMoveOccupant(occupant, anchor),
            Is.True);

        AssertOccupantPlacement(grid, occupant, anchor);
    }

    [Test]
    public void TryMoveOccupant_OccupiedDestination_LeavesStateUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Vector2Int start = new Vector2Int(2, 3);
        Vector2Int otherAnchor = new Vector2Int(4, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        Assert.That(
            grid.TryPlaceOccupant(other, otherAnchor),
            Is.True);

        Assert.That(
            grid.TryMoveOccupant(
                occupant, new Vector2Int(3, 3)),
            Is.False);

        AssertOccupantPlacement(grid, occupant, start);
        AssertOccupantPlacement(grid, other, otherAnchor);
    }

    [Test]
    public void TryMoveOccupant_BlockedTerrain_LeavesStateUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int start = new Vector2Int(1, 3);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        grid.GetTile(new Vector2Int(3, 2)).IsWalkable = false;

        Assert.That(
            grid.TryMoveOccupant(
                occupant, new Vector2Int(2, 3)),
            Is.False);

        AssertOccupantPlacement(grid, occupant, start);
    }

    [Test]
    public void TryMoveOccupant_InternalWall_LeavesStateUnchanged()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int start = new Vector2Int(1, 3);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        grid.SetWall(
            new Vector2Int(2, 3),
            new Vector2Int(3, 3),
            true);

        Assert.That(
            grid.TryMoveOccupant(
                occupant, new Vector2Int(2, 3)),
            Is.False);

        AssertOccupantPlacement(grid, occupant, start);
    }

    [TestCase(0, 0)]
    [TestCase(4, 2)]
    [TestCase(-1, 2)]
    [TestCase(2, 5)]
    public void TryMoveOccupant_OutOfBounds_LeavesStateUnchanged(
        int x, int y)
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Vector2Int start = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        Assert.That(
            grid.TryMoveOccupant(
                occupant, new Vector2Int(x, y)),
            Is.False);

        AssertOccupantPlacement(grid, occupant, start);
    }

    [Test]
    public void TryMoveOccupant_UnplacedOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(2, 2);

        Assert.That(
            grid.TryMoveOccupant(
                occupant, new Vector2Int(2, 2)),
            Is.False);

        AssertGridIsEmpty(grid);
    }

    [Test]
    public void TryMoveOccupant_NullOccupant_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);

        Assert.That(
            grid.TryMoveOccupant(null, new Vector2Int(2, 2)),
            Is.False);
    }

    [Test]
    public void TryMoveOccupant_DoesNotValidateTraversalPath()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        GridOccupant occupant = new GridOccupant(1, 1);

        Vector2Int start = new Vector2Int(2, 2);
        Vector2Int destination = new Vector2Int(3, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, start),
            Is.True);

        grid.SetWall(start, destination, true);

        Assert.That(
            grid.IsConnected(start, destination),
            Is.False);

        Assert.That(
            grid.TryMoveOccupant(occupant, destination),
            Is.True);

        AssertOccupantPlacement(grid, occupant, destination);
    }

    #endregion

    #region Grid Ownership

    [Test]
    public void CanPlaceOccupant_OwnedByOtherGrid_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            otherGrid.CanPlaceOccupant(occupant, anchor),
            Is.False);

        AssertOccupantPlacement(grid, occupant, anchor);
        AssertGridIsEmpty(otherGrid);
    }

    [Test]
    public void TryPlaceOccupant_OwnedByOtherGrid_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            otherGrid.TryPlaceOccupant(occupant, anchor),
            Is.False);

        AssertOccupantPlacement(grid, occupant, anchor);
        AssertGridIsEmpty(otherGrid);
    }

    [Test]
    public void TryMoveOccupant_OwnedByOtherGrid_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            otherGrid.TryMoveOccupant(
                occupant, new Vector2Int(3, 3)),
            Is.False);

        AssertOccupantPlacement(grid, occupant, anchor);
        AssertGridIsEmpty(otherGrid);
    }

    [Test]
    public void TryRemoveOccupant_OwnedByOtherGrid_ReturnsFalse()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            otherGrid.TryRemoveOccupant(occupant),
            Is.False);

        AssertOccupantPlacement(grid, occupant, anchor);
        AssertGridIsEmpty(otherGrid);
    }

    [Test]
    public void Occupant_RemovedFromGrid_CanJoinAnotherGrid()
    {
        BattlefieldGrid grid = new BattlefieldGrid(5, 5);
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Assert.That(
            grid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        Assert.That(
            grid.TryRemoveOccupant(occupant),
            Is.True);

        Assert.That(
            otherGrid.TryPlaceOccupant(occupant, anchor),
            Is.True);

        AssertGridIsEmpty(grid);
        AssertOccupantPlacement(otherGrid, occupant, anchor);
    }

    #endregion

    #region Test Helpers

    private static void AssertOccupantPlacement(
        BattlefieldGrid grid,
        GridOccupant occupant,
        Vector2Int expectedAnchor)
    {
        Assert.That(occupant.IsPlaced, Is.True);
        Assert.That(occupant.Grid, Is.SameAs(grid));
        Assert.That(occupant.Anchor, Is.EqualTo(expectedAnchor));

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                GridTile tile = grid.GetTile(coordinates);

                bool shouldContainOccupant =
                    x >= expectedAnchor.x
                    && x < expectedAnchor.x + occupant.Width
                    && y <= expectedAnchor.y
                    && y > expectedAnchor.y - occupant.Height;

                if (shouldContainOccupant)
                {
                    Assert.That(
                        tile.Occupant,
                        Is.SameAs(occupant),
                        $"Missing occupant at {coordinates}.");

                    Assert.That(tile.IsOccupied, Is.True);
                }
                else
                {
                    Assert.That(
                        tile.Occupant,
                        Is.Not.SameAs(occupant),
                        $"Unexpected occupant at {coordinates}.");
                }
            }
        }
    }

    private static void AssertGridIsEmpty(BattlefieldGrid grid)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                GridTile tile = grid.GetTile(coordinates);

                Assert.That(
                    tile.IsOccupied,
                    Is.False,
                    $"Unexpected occupancy at {coordinates}.");

                Assert.That(tile.Occupant, Is.Null);
            }
        }
    }

    #endregion
}