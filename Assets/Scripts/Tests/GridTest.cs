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
    [SerializeField] private BattlefieldPointer battlefieldPointer;

    [Header("Debug Settings")]
    [SerializeField] private bool logPerformance = true;
    [SerializeField] private bool logHoveredTiles;
    [SerializeField] private bool enableTerrainTesting;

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
    }

    private void Update()
    {
        if (!enableTerrainTesting || battlefieldPointer == null)
        {
            return;
        }

        bool makeInaccessible = Input.GetKeyDown(KeyCode.Q);
        bool makeAccessible = Input.GetKeyDown(KeyCode.W);

        if (makeInaccessible == makeAccessible)
        {
            return;
        }

        GridTile tile = battlefieldPointer.GetCurrentTile();

        if (tile == null)
        {
            return;
        }

        if (makeInaccessible && tile.IsWalkable)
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

    private void RebuildRenderer()
    {
        if (gridRenderer != null)
        {
            gridRenderer.Rebuild();
        }
    }

    private void OnHoveredTileChanged(
        GridTile previousTile,
        GridTile currentTile)
    {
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

    private void OnDestroy()
    {
        if (battlefieldPointer != null)
        {
            battlefieldPointer.HoveredTileChanged -=
                OnHoveredTileChanged;
        }
    }
}