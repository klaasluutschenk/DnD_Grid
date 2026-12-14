using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class GridTest : MonoBehaviour
{
    [SerializeField] private int width = 100;
    [SerializeField] private int height = 50;

    [Header("Tests")]
    [SerializeField] private bool testCoordinates;
    [SerializeField] private bool testConnectivity;
    [SerializeField] private bool testFootprints;
    [SerializeField] private bool testFootprintValidation;
    [SerializeField] private bool testOccupantValidation;
    [SerializeField] private bool testOccupantPlacement;
    [SerializeField] private bool testOccupantMovement;

    [SerializeField] private BattlefieldGridRenderer gridRenderer;

    private BattlefieldGrid grid;

    private void Start()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        grid = new BattlefieldGrid(width, height);
        
        stopwatch.Stop();

        gridRenderer.Initialize(grid);

        Debug.Log(
            $"Generated {width * height} Tiles in " +
            $"{stopwatch.Elapsed.TotalMilliseconds:F3} ms.");

        if (testCoordinates)
        {
            TestCoordinateConversion();

            Debug.Log(grid.GetTile(new Vector2(-2.51f, 0f)) == null);
            Debug.Log(grid.GetTile(new Vector2(2.5f, 0f)) == null);
            Debug.Log(grid.GetTile(new Vector2(-2.5f, 0f)) != null);
            Debug.Log(grid.GetTile(new Vector2(2.49f, 0f)) != null);
        }

        if (testConnectivity)
        {
            TestConnectivity();
            TestInvalidConnections();
        }

        if (testFootprints)
        {
            TestFootprints();
        }

        if (testFootprintValidation)
        {
            TestFootprintValidation();
        }

        if (testOccupantValidation)
        {
            TestOccupantValidation();
        }

        if (testOccupantPlacement)
        {
            TestOccupantPlacement();
        }

        if (testOccupantMovement)
        {
            TestOccupantMovement();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TestFStart();
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            TestFStop();
        }
    }

    private void TestFStart()
    {
        for (int x = 1; x <= 3; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                grid.GetTile(new Vector2Int(x, y)).IsWalkable = false;
            }
        }

        gridRenderer.Rebuild();
    }

    private void TestFStop()
    {
        for (int x = 1; x <= 3; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                grid.GetTile(new Vector2Int(x, y)).IsWalkable = true;
            }
        }

        gridRenderer.Rebuild();
    }

    private void TestCoordinateConversion()
    {
        Vector2Int first = Vector2Int.zero;
        Vector2Int last = new Vector2Int(
            grid.Width - 1, grid.Height - 1);

        Debug.Log($"Grid Origin: {grid.Origin}");
        Debug.Log($"First Tile: {grid.GridToWorld(first)}");
        Debug.Log($"Last Tile: {grid.GridToWorld(last)}");
        Debug.Log($"World Zero: {grid.WorldToGrid(Vector2.zero)}");

        int errors = 0;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);
                Vector2 worldPosition = grid.GridToWorld(coordinates);

                if (grid.WorldToGrid(worldPosition) != coordinates)
                {
                    errors++;
                }
            }
        }

        Debug.Log($"Coordinate conversion errors: {errors}");
    }

    private void TestConnectivity()
    {
        Vector2Int center = new Vector2Int(2, 2);
        Vector2Int right = new Vector2Int(3, 2);
        Vector2Int top = new Vector2Int(2, 3);

        Debug.Log($"Initial right connection: " +
            $"{grid.IsConnected(center, right)}");

        Debug.Log($"Initial top connection: " +
            $"{grid.IsConnected(center, top)}");

        grid.SetWall(center, right, true);
        grid.SetWall(center, top, true);

        Debug.Log($"Center to Right: " +
            $"{grid.IsConnected(center, right)}");

        Debug.Log($"Right to Center: " +
            $"{grid.IsConnected(right, center)}");

        Debug.Log($"Center to Top: " +
            $"{grid.IsConnected(center, top)}");

        Debug.Log($"Top to Center: " +
            $"{grid.IsConnected(top, center)}");

        grid.SetWall(right, center, false);
        grid.SetWall(top, center, false);

        Debug.Log($"Right connection restored: " +
            $"{grid.IsConnected(center, right)}");

        Debug.Log($"Top connection restored: " +
            $"{grid.IsConnected(center, top)}");
    }

    private void TestInvalidConnections()
    {
        Vector2Int center = new Vector2Int(2, 2);

        Debug.Log($"Diagonal: " +
            $"{grid.IsConnected(center, new Vector2Int(3, 3))}");

        Debug.Log($"Same Tile: " +
            $"{grid.IsConnected(center, center)}");

        Debug.Log($"Two Tiles away: " +
            $"{grid.IsConnected(center, new Vector2Int(4, 2))}");

        Debug.Log($"Outside Grid: " +
            $"{grid.IsConnected(Vector2Int.zero, Vector2Int.left)}");
    }

    private void TestFootprints()
    {
        Vector2Int anchor = new Vector2Int(2, 2);

        LogFootprint(anchor, 1, 1);
        LogFootprint(anchor, 2, 2);
        LogFootprint(anchor, 3, 3);
        LogFootprint(anchor, 3, 2);

        // Intentionally extends outside the Grid.
        LogFootprint(Vector2Int.zero, 2, 2);
    }

    private void LogFootprint(
        Vector2Int anchor, int width, int height)
    {
        var coordinates = grid.GetFootprintCoordinates(
            anchor, width, height);

        Debug.Log(
            $"Footprint {width}x{height} at {anchor}: " +
            $"{coordinates.Count} Tiles — " +
            string.Join(", ", coordinates));
    }

    private void TestFootprintValidation()
    {
        Vector2Int anchor = new Vector2Int(2, 2);

        Debug.Log($"Valid 1x1: " +
            $"{grid.IsFootprintValid(anchor, 1, 1)}");

        Debug.Log($"Valid 2x2: " +
            $"{grid.IsFootprintValid(anchor, 2, 2)}");

        Debug.Log($"Valid 3x3: " +
            $"{grid.IsFootprintValid(anchor, 3, 3)}");

        Debug.Log($"Out of bounds: " +
            $"{grid.IsFootprintValid(anchor, 4, 4)}");

        // Inaccessible terrain.
        GridTile tile = grid.GetTile(new Vector2Int(3, 1));

        tile.IsWalkable = false;

        Debug.Log($"Blocked terrain: " +
            $"{grid.IsFootprintValid(anchor, 2, 2)}");

        tile.IsWalkable = true;

        // Internal vertical wall.
        grid.SetWall(
            new Vector2Int(2, 1),
            new Vector2Int(3, 1), true);

        Debug.Log($"Internal vertical wall: " +
            $"{grid.IsFootprintValid(anchor, 2, 2)}");

        grid.SetWall(
            new Vector2Int(2, 1),
            new Vector2Int(3, 1), false);

        // Internal horizontal wall.
        grid.SetWall(
            new Vector2Int(3, 2),
            new Vector2Int(3, 1), true);

        Debug.Log($"Internal horizontal wall: " +
            $"{grid.IsFootprintValid(anchor, 2, 2)}");

        grid.SetWall(
            new Vector2Int(3, 2),
            new Vector2Int(3, 1), false);

        // External wall.
        grid.SetWall(
            new Vector2Int(3, 2),
            new Vector2Int(4, 2), true);

        Debug.Log($"External wall: " +
            $"{grid.IsFootprintValid(anchor, 2, 2)}");

        grid.SetWall(
            new Vector2Int(3, 2),
            new Vector2Int(4, 2), false);
    }

    private void TestOccupantValidation()
    {
        GridOccupant occupant = new GridOccupant(2, 2);
        Vector2Int anchor = new Vector2Int(2, 2);

        Debug.Log($"Initially placed: {occupant.IsPlaced}");

        Debug.Log($"Valid placement: " +
            $"{grid.CanPlaceOccupant(occupant, anchor)}");

        Debug.Log($"Out of bounds: " +
            $"{grid.CanPlaceOccupant(occupant, Vector2Int.zero)}");

        Debug.Log($"Null occupant: " +
            $"{grid.CanPlaceOccupant(null, anchor)}");

        GridTile tile = grid.GetTile(new Vector2Int(3, 1));
        tile.IsWalkable = false;

        Debug.Log($"Blocked terrain: " +
            $"{grid.CanPlaceOccupant(occupant, anchor)}");

        tile.IsWalkable = true;

        grid.SetWall(
            new Vector2Int(2, 2),
            new Vector2Int(3, 2), true);

        Debug.Log($"Internal wall: " +
            $"{grid.CanPlaceOccupant(occupant, anchor)}");

        grid.SetWall(
            new Vector2Int(2, 2),
            new Vector2Int(3, 2), false);

        Debug.Log($"Placement restored: " +
            $"{grid.CanPlaceOccupant(occupant, anchor)}");

        Debug.Log($"Still unplaced: {!occupant.IsPlaced}");
    }

    private void TestOccupantPlacement()
    {
        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Vector2Int anchor = new Vector2Int(2, 2);

        Debug.Log($"Placement successful: " +
            $"{grid.TryPlaceOccupant(occupant, anchor)}");

        Debug.Log($"Occupant is placed: {occupant.IsPlaced}");

        Debug.Log($"Correct Grid reference: " +
            $"{occupant.Grid == grid}");

        Debug.Log($"Correct anchor: " +
            $"{occupant.Anchor == anchor}");

        int occupiedTiles = 0;

        foreach (Vector2Int coordinates in
            grid.GetFootprintCoordinates(anchor, 2, 2))
        {
            if (grid.GetTile(coordinates).Occupant == occupant)
            {
                occupiedTiles++;
            }
        }

        Debug.Log($"Correctly occupied Tiles: {occupiedTiles}");

        Debug.Log($"Overlapping entity allowed: " +
            $"{grid.CanPlaceOccupant(other, anchor)}");

        Debug.Log($"Self overlap allowed: " +
            $"{grid.CanPlaceOccupant(occupant, anchor)}");

        Debug.Log($"Duplicate placement allowed: " +
            $"{grid.TryPlaceOccupant(occupant, anchor)}");

        Debug.Log($"Removal successful: " +
            $"{grid.TryRemoveOccupant(occupant)}");

        Debug.Log($"Occupant is placed: {occupant.IsPlaced}");

        Debug.Log($"Grid reference cleared: " +
            $"{occupant.Grid == null}");

        Debug.Log($"Anchor cleared: " +
            $"{occupant.Anchor == null}");

        occupiedTiles = 0;

        foreach (Vector2Int coordinates in
            grid.GetFootprintCoordinates(anchor, 2, 2))
        {
            if (grid.GetTile(coordinates).IsOccupied)
            {
                occupiedTiles++;
            }
        }

        Debug.Log($"Remaining occupied Tiles: {occupiedTiles}");
    }

    private void TestOccupantMovement()
    {
        GridOccupant occupant = new GridOccupant(2, 2);
        GridOccupant other = new GridOccupant(1, 1);

        Vector2Int start = new Vector2Int(1, 3);
        Vector2Int destination = new Vector2Int(2, 3);

        grid.TryPlaceOccupant(occupant, start);
        grid.TryPlaceOccupant(other, new Vector2Int(4, 2));

        // Move one Tile to the right.
        Debug.Log($"Movement successful: " +
            $"{grid.TryMoveOccupant(occupant, destination)}");

        Debug.Log($"Correct anchor: " +
            $"{occupant.Anchor == destination}");

        Debug.Log($"Previous Tile cleared: " +
            $"{!grid.GetTile(new Vector2Int(1, 3)).IsOccupied}");

        Debug.Log($"Overlapping Tile retained: " +
            $"{grid.GetTile(new Vector2Int(2, 3)).Occupant == occupant}");

        Debug.Log($"New Tile occupied: " +
            $"{grid.GetTile(new Vector2Int(3, 3)).Occupant == occupant}");

        // Attempt to move into another occupant.
        Debug.Log($"Blocked movement: " +
            $"{grid.TryMoveOccupant(occupant, new Vector2Int(3, 3))}");

        Debug.Log($"Anchor unchanged: " +
            $"{occupant.Anchor == destination}");

        Debug.Log($"Other occupant unchanged: " +
            $"{grid.GetTile(new Vector2Int(4, 2)).Occupant == other}");

        int occupiedTiles = 0;

        foreach (Vector2Int coordinates in
            grid.GetFootprintCoordinates(destination, 2, 2))
        {
            if (grid.GetTile(coordinates).Occupant == occupant)
            {
                occupiedTiles++;
            }
        }

        Debug.Log($"Remaining occupied Tiles: {occupiedTiles}");

        // Attempt to move outside the Grid.
        Debug.Log($"Out of bounds movement: " +
            $"{grid.TryMoveOccupant(occupant, Vector2Int.zero)}");

        // Attempt to move to the current position.
        Debug.Log($"Same position movement: " +
            $"{grid.TryMoveOccupant(occupant, destination)}");

        // Test ownership using a second Grid.
        BattlefieldGrid otherGrid = new BattlefieldGrid(5, 5);

        Debug.Log($"Cross-grid placement: " +
            $"{otherGrid.TryPlaceOccupant(occupant, destination)}");

        Debug.Log($"Cross-grid movement: " +
            $"{otherGrid.TryMoveOccupant(occupant, destination)}");

        Debug.Log($"Cross-grid removal: " +
            $"{otherGrid.TryRemoveOccupant(occupant)}");

        // Restore the test Grid.
        grid.TryRemoveOccupant(occupant);
        grid.TryRemoveOccupant(other);
    }
}