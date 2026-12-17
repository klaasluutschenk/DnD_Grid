using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class GridTest : MonoBehaviour
{
    [Header("Grid Configuration")]
    [SerializeField, Min(1)] private int width = 30;
    [SerializeField, Min(1)] private int height = 18;
    [SerializeField, Min(0.001f)] private float cellSize = 1f;

    [SerializeField] private bool useCustomOrigin;
    [SerializeField] private Vector2 origin;

    [Header("Components")]
    [SerializeField] private BattlefieldGridRenderer gridRenderer;
    [SerializeField] private BattlefieldHighlightRenderer highlightRenderer;
    [SerializeField] private BattlefieldOutlineRenderer outlineRenderer;
    [SerializeField] private BattlefieldPointer battlefieldPointer;
    [SerializeField] private GridMovementTest movementTest;
    [SerializeField] private GridRadiusTest radiusTest;

    [Header("Debug Settings")]
    [SerializeField] private bool logPerformance = true;
    [SerializeField] private bool logHoveredTiles;
    [SerializeField] private bool enableTerrainTesting;

    [Header("Highlight Testing")]
    [SerializeField] private bool enableHighlightTesting;

    [SerializeField]
    private Color storedAreaColor =
        new Color(0.65f, 0.2f, 0.9f, 0.4f);

    [SerializeField]
    private Color movementColor =
        new Color(0f, 1f, 0f, 0.4f);

    [SerializeField]
    private Color radiusColor =
        new Color(0f, 0f, 1f, 0.4f);

    [SerializeField]
    private Color selectionColor =
        new Color(1f, 1f, 0f, 0.4f);

    private bool showStoredArea;
    private bool showMovement;
    private bool showRadius;
    private bool showSelection;
    private bool previousRadiusActive;
    private BattlefieldGrid grid;

    private void Start()
    {
        InitializeGrid();
    }

    private void InitializeGrid()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        grid = useCustomOrigin
            ? new BattlefieldGrid(width, height, cellSize, origin)
            : new BattlefieldGrid(width, height, cellSize);

        stopwatch.Stop();

        if (logPerformance)
        {
            Debug.Log(
                $"Generated {width * height} Tiles in " +
                $"{stopwatch.Elapsed.TotalMilliseconds:F3} ms."
            );
        }

        if (gridRenderer != null)
        {
            stopwatch.Restart();

            gridRenderer.Initialize(grid);

            stopwatch.Stop();

            if (logPerformance)
            {
                Debug.Log(
                    $"Generated Grid mesh in " +
                    $"{stopwatch.Elapsed.TotalMilliseconds:F3} ms."
                );
            }
        }

        if (battlefieldPointer != null)
        {
            battlefieldPointer.HoveredTileChanged +=
                OnHoveredTileChanged;

            battlefieldPointer.Initialize(grid);
        }

        if (highlightRenderer != null)
        {
            highlightRenderer.Initialize(grid);
        }

        if (outlineRenderer != null)
        {
            outlineRenderer.Initialize(grid);
        }

        if (movementTest != null)
        {
            movementTest.HoverFootprintChanged +=
                OnHoverFootprintChanged;

            movementTest.Initialize(
                grid,
                battlefieldPointer,
                highlightRenderer);
        }

        if (radiusTest != null)
        {
            radiusTest.Initialize(
                grid,
                battlefieldPointer,
                highlightRenderer);
        }
    }

    private void Update()
    {
        TestHighlightInput();

        if (!enableTerrainTesting || battlefieldPointer == null)
        {
            return;
        }

        bool makeInaccessible = Input.GetKeyDown(KeyCode.Q);
        bool makeAccessible = Input.GetKeyDown(KeyCode.E);

        if (makeInaccessible == makeAccessible)
        {
            return;
        }

        GridTile tile = battlefieldPointer.GetCurrentTile();

        if (tile == null)
        {
            return;
        }

        if (makeInaccessible &&
        tile.IsWalkable &&
        !tile.IsOccupied)
        {
            tile.IsWalkable = false;
            RebuildRenderer();
        }
        else if (makeAccessible && !tile.IsWalkable)
        {
            tile.IsWalkable = true;
            RebuildRenderer();
        }
    }

    private void LateUpdate()
    {
        bool radiusActive =
            radiusTest != null &&
            radiusTest.IsRadiusActive;

        if (radiusActive == previousRadiusActive)
        {
            return;
        }

        previousRadiusActive = radiusActive;

        GridTile currentTile = battlefieldPointer != null
            ? battlefieldPointer.GetCurrentTile()
            : null;

        UpdateHoverOutline(currentTile);
    }

    private void RebuildRenderer()
    {
        if (gridRenderer != null)
        {
            gridRenderer.Rebuild();
        }

        if (movementTest != null)
        {
            movementTest.RefreshMovement();
        }
    }

    private void OnHoveredTileChanged(
        GridTile previousTile,
        GridTile currentTile)
    {
        UpdateHoverOutline(currentTile);

        if (!logHoveredTiles)
        {
            return;
        }

        if (currentTile == null)
        {
            Debug.Log("No hovered Tile.");
            return;
        }

        Debug.Log($"Hovered Tile: {currentTile.Coordinates}");
    }

    private void OnHoverFootprintChanged()
    {
        bool hasMovementSelection =
            movementTest != null &&
            movementTest.isActiveAndEnabled &&
            movementTest.HasMovementSelection;

        if (highlightRenderer != null)
        {
            highlightRenderer.SetGroupFamilyVisible(
                GridRadiusTest.StoredAreaPrefix,
                !hasMovementSelection);
        }

        GridTile currentTile = battlefieldPointer != null
            ? battlefieldPointer.GetCurrentTile()
            : null;

        UpdateHoverOutline(currentTile);
    }

    private void UpdateHoverOutline(GridTile tile)
    {
        if (outlineRenderer == null)
        {
            return;
        }

        if (tile == null)
        {
            outlineRenderer.ClearOutline();
            return;
        }

        // Preview the selected character's destination.
        if (movementTest != null &&
            movementTest.isActiveAndEnabled &&
            movementTest.HasMovementSelection)
        {
            Vector2Int size = movementTest.HoverFootprintSize;

            outlineRenderer.SetOutline(
                tile.Coordinates,
                size.x,
                size.y);

            return;
        }

        // Radius Viewer targets individual Tiles.
        if (radiusTest != null &&
            radiusTest.IsRadiusActive)
        {
            outlineRenderer.SetOutline(tile.Coordinates);

            return;
        }

        // Outline the entire hovered character.
        GridOccupant occupant = tile.Occupant;

        if (occupant != null && occupant.IsPlaced)
        {
            outlineRenderer.SetOutline(
                occupant.Anchor,
                occupant.Width,
                occupant.Height);

            return;
        }

        // Default single-Tile outline.
        outlineRenderer.SetOutline(tile.Coordinates);
    }

    private void OnDestroy()
    {
        if (battlefieldPointer != null)
        {
            battlefieldPointer.HoveredTileChanged -=
                OnHoveredTileChanged;
        }

        if (movementTest != null)
        {
            movementTest.HoverFootprintChanged -=
                OnHoverFootprintChanged;
        }
    }

    private void TestHighlightInput()
    {
        if (!enableHighlightTesting || highlightRenderer == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            showStoredArea = !showStoredArea;

            if (showStoredArea)
            {
                highlightRenderer.SetGroup(
                    "Test.StoredArea",
                    grid.GetFootprintCoordinates(
                        new Vector2Int(1, 3), 3, 3),
                    storedAreaColor,
                    1
                );
            }
            else
            {
                highlightRenderer.RemoveGroup("Test.StoredArea");
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            showMovement = !showMovement;

            if (showMovement)
            {
                highlightRenderer.SetGroup(
                    "Test.Movement",
                    grid.GetFootprintCoordinates(
                        new Vector2Int(2, 4), 2, 3),
                    movementColor,
                    2
                );
            }
            else
            {
                highlightRenderer.RemoveGroup("Test.Movement");
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            showRadius = !showRadius;

            if (showRadius)
            {
                highlightRenderer.SetGroup(
                    "Test.Radius",
                    grid.GetFootprintCoordinates(
                        new Vector2Int(0, 2), 3, 2),
                    radiusColor,
                    3
                );
            }
            else
            {
                highlightRenderer.RemoveGroup("Test.Radius");
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            showSelection = !showSelection;

            if (showSelection)
            {
                highlightRenderer.SetGroup(
                    "Test.Selection",
                    new Vector2Int[]
                    {
                    new Vector2Int(2, 2)
                    },
                    selectionColor,
                    4
                );
            }
            else
            {
                highlightRenderer.RemoveGroup("Test.Selection");
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            highlightRenderer.ClearHighlights();

            showStoredArea = false;
            showMovement = false;
            showRadius = false;
            showSelection = false;
        }
    }
}