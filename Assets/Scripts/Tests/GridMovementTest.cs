using System.Collections.Generic;
using UnityEngine;

public class GridMovementTest : MonoBehaviour
{
    [Header("Map")]
    [SerializeField] private bool useAlleyWalls = true;

    [Header("Occupant Appearance")]
    [SerializeField] private Sprite occupantSprite;

    [SerializeField]
    private Color playerTeamColor =
        new Color(0.2f, 0.6f, 1f);

    [SerializeField]
    private Color enemyTeamColor =
        new Color(0.65f, 0.2f, 0.65f);

    [SerializeField, Range(0.1f, 1f)]
    private float occupantScale = 0.7f;

    [Header("Spawning")]
    [SerializeField, Range(1, 3)]
    private int spawnSize = 1;

    [SerializeField] private bool spawnPlayerTeam = true;

    [Header("Movement Settings")]
    [SerializeField, Range(0, 20)]
    private int movement = 6;

    [SerializeField]
    private Color reachableColor =
        new Color(0f, 1f, 0f, 0.4f);

    [SerializeField]
    private Color blockedColor =
        new Color(1f, 0f, 0f, 0.4f);

    [SerializeField]
    private Color selectionColor =
        new Color(1f, 1f, 0f, 0.4f);

    [SerializeField]
    private Color unreachableColor =
        new Color(1f, 0.5f, 0f, 0.4f);

    private GridOccupant selectedOccupant;
    public bool HasMovementSelection =>
    selectedOccupant != null;

    public Vector2Int HoverFootprintSize =>
    selectedOccupant != null
        ? new Vector2Int(
            selectedOccupant.Width,
            selectedOccupant.Height)
        : Vector2Int.one;

    public event System.Action HoverFootprintChanged;

    private int lastCalculatedMovement;

    private BattlefieldGrid grid;
    private BattlefieldPointer battlefieldPointer;
    private BattlefieldHighlightRenderer highlightRenderer;

    private readonly Dictionary<GridOccupant, TestUnit> units =
        new Dictionary<GridOccupant, TestUnit>();

    private class TestUnit
    {
        public SpriteRenderer Renderer { get; }
        public bool IsPlayerTeam { get; }

        public TestUnit(
            SpriteRenderer renderer, bool isPlayerTeam)
        {
            Renderer = renderer;
            IsPlayerTeam = isPlayerTeam;
        }
    }

    public void Initialize(
        BattlefieldGrid grid,
        BattlefieldPointer battlefieldPointer,
        BattlefieldHighlightRenderer highlightRenderer)
    {
        this.grid = grid;
        this.battlefieldPointer = battlefieldPointer;
        this.highlightRenderer = highlightRenderer;

        if (useAlleyWalls)
        {
            GenerateAlleyWalls();
        }
    }

    private void Update()
    {
        if (grid == null || battlefieldPointer == null)
        {
            return;
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            HandleMovementInput();
            return;
        }

        ClearSelection();

        if (Input.GetKey(KeyCode.R))
        {
            return;
        }

        HandleSpawnSettings();

        if (Input.GetKey(KeyCode.Z) &&
            Input.GetMouseButtonDown(0))
        {
            SpawnOccupant();
        }

        if (Input.GetKeyDown(KeyCode.Delete))
        {
            RemoveOccupant();
        }
    }

    private void GenerateAlleyWalls()
    {
        if (grid.Width != 30 || grid.Height != 18)
        {
            Debug.LogWarning(
                "Alley walls require a 30 x 18 Grid.");

            return;
        }

        bool[,] rooftops = new bool[grid.Width, grid.Height];

        // Top-left building.
        MarkRoof(rooftops, 1, 12, 6, 18);

        // Top-middle building.
        MarkRoof(rooftops, 10, 14, 19, 18);
        MarkRoof(rooftops, 10, 10, 14, 14);

        // Top-right building.
        MarkRoof(rooftops, 23, 11, 30, 18);

        // Bottom-left building.
        MarkRoof(rooftops, 0, 0, 6, 6);

        // Bottom-middle building.
        MarkRoof(rooftops, 9, 2, 23, 6);
        MarkRoof(rooftops, 18, 6, 23, 7);
        MarkRoof(rooftops, 18, 7, 21, 10);

        // Bottom-right building.
        MarkRoof(rooftops, 26, 0, 30, 7);

        int wallCount = 0;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int coordinates = new Vector2Int(x, y);

                if (x < grid.Width - 1 &&
                    rooftops[x, y] != rooftops[x + 1, y])
                {
                    grid.SetWall(
                        coordinates,
                        coordinates + Vector2Int.right,
                        true);

                    wallCount++;
                }

                if (y < grid.Height - 1 &&
                    rooftops[x, y] != rooftops[x, y + 1])
                {
                    grid.SetWall(
                        coordinates,
                        coordinates + Vector2Int.up,
                        true);

                    wallCount++;
                }
            }
        }

        Debug.Log($"Generated {wallCount} Alley walls.");
    }

    private void MarkRoof(
        bool[,] rooftops,
        int minX,
        int minY,
        int maxX,
        int maxY)
    {
        for (int x = minX; x < maxX; x++)
        {
            for (int y = minY; y < maxY; y++)
            {
                rooftops[x, y] = true;
            }
        }
    }

    private void HandleSpawnSettings()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            spawnSize = 1;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            spawnSize = 2;
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            spawnSize = 3;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            spawnPlayerTeam = !spawnPlayerTeam;

            Debug.Log(spawnPlayerTeam
                ? "Spawning Player Team."
                : "Spawning Enemy Team.");
        }
    }

    private void SpawnOccupant()
    {
        GridTile tile = battlefieldPointer.GetCurrentTile();

        if (tile == null || occupantSprite == null)
        {
            return;
        }

        GridOccupant occupant =
            new GridOccupant(spawnSize, spawnSize);

        if (!grid.TryPlaceOccupant(
            occupant, tile.Coordinates))
        {
            Debug.Log("Invalid spawn position.");
            return;
        }

        GameObject unitObject =
            new GameObject($"Test Unit {spawnSize}x{spawnSize}");

        unitObject.transform.SetParent(transform);

        SpriteRenderer renderer =
            unitObject.AddComponent<SpriteRenderer>();

        renderer.sprite = occupantSprite;
        renderer.sortingOrder = 0;

        renderer.color = spawnPlayerTeam
            ? playerTeamColor
            : enemyTeamColor;

        units.Add(
            occupant,
            new TestUnit(renderer, spawnPlayerTeam));

        UpdateUnitTransform(occupant);

        HoverFootprintChanged?.Invoke();
    }

    private void UpdateUnitTransform(GridOccupant occupant)
    {
        SpriteRenderer renderer = units[occupant].Renderer;

        Vector2 anchorCenter =
            grid.GridToWorld(occupant.Anchor.Value);

        Vector2 footprintCenter = anchorCenter +
            new Vector2(
                (occupant.Width - 1) * grid.CellSize / 2f,
                -(occupant.Height - 1) * grid.CellSize / 2f);

        renderer.transform.position = new Vector3(
            footprintCenter.x,
            footprintCenter.y,
            0f);

        Vector3 spriteSize = occupantSprite.bounds.size;

        renderer.transform.localScale = new Vector3(
            occupant.Width * grid.CellSize *
                occupantScale / spriteSize.x,
            occupant.Height * grid.CellSize *
                occupantScale / spriteSize.y,
            1f);
    }

    private void RemoveOccupant()
    {
        GridTile tile = battlefieldPointer.GetCurrentTile();

        if (tile == null || !tile.IsOccupied)
        {
            return;
        }

        GridOccupant occupant = tile.Occupant;

        if (!units.TryGetValue(occupant, out TestUnit unit))
        {
            return;
        }

        if (!grid.TryRemoveOccupant(occupant))
        {
            return;
        }

        units.Remove(occupant);

        Destroy(unit.Renderer.gameObject);

        HoverFootprintChanged?.Invoke();
    }

    private void HandleMovementInput()
    {
        if (Input.GetKeyDown(KeyCode.Equals) ||
            Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            movement = Mathf.Min(movement + 1, 20);
        }

        if (Input.GetKeyDown(KeyCode.Minus) ||
            Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            movement = Mathf.Max(movement - 1, 0);
        }

        if (selectedOccupant != null &&
            movement != lastCalculatedMovement)
        {
            RefreshMovement();
        }

        if (!Input.GetMouseButtonDown(0))
        {
            return;
        }

        GridTile tile = battlefieldPointer.GetCurrentTile();

        if (tile == null)
        {
            return;
        }

        if (selectedOccupant == null)
        {
            SelectOccupant(tile);
        }
        else
        {
            MoveSelectedOccupant(tile);
        }
    }

    private void SelectOccupant(GridTile tile)
    {
        if (!tile.IsOccupied ||
            !units.ContainsKey(tile.Occupant))
        {
            return;
        }

        selectedOccupant = tile.Occupant;

        RefreshMovement();

        HoverFootprintChanged?.Invoke();
    }

    public void RefreshMovement()
    {
        if (selectedOccupant == null ||
            highlightRenderer == null)
        {
            return;
        }

        lastCalculatedMovement = movement;

        bool isPlayerTeam =
            units[selectedOccupant].IsPlayerTeam;

        MovementResult result =
            MovementCalculator.CalculateMovement(
                grid,
                selectedOccupant,
                movement,
                other => units.TryGetValue(
                    other, out TestUnit unit) &&
                    unit.IsPlayerTeam == isPlayerTeam);

        highlightRenderer.SetGroup(
            "Movement.Reachable",
            result.ReachableDestinations,
            reachableColor,
            2);

        highlightRenderer.SetGroup(
            "Movement.Unreachable",
            result.UnreachableDestinations,
            unreachableColor,
            2);

        highlightRenderer.SetGroup(
            "Movement.Blocked",
            result.BlockedDestinations,
            blockedColor,
            2);

        highlightRenderer.SetGroup(
            "Movement.Selection",
            grid.GetFootprintCoordinates(
                selectedOccupant.Anchor.Value,
                selectedOccupant.Width,
                selectedOccupant.Height),
            selectionColor,
            4);

        Debug.Log(
            $"Movement: {movement} | " +
            $"Reachable: {result.ReachableDestinations.Count} | " +
            $"Unreachable: {result.UnreachableDestinations.Count} | " +
            $"Blocked: {result.BlockedDestinations.Count}");
    }

    private void MoveSelectedOccupant(GridTile tile)
    {
        if (!grid.TryMoveOccupant(
            selectedOccupant, tile.Coordinates))
        {
            Debug.Log("Invalid Movement destination.");
            return;
        }

        UpdateUnitTransform(selectedOccupant);

        ClearSelection();
    }

    private void ClearSelection()
    {
        if (selectedOccupant == null)
        {
            return;
        }

        selectedOccupant = null;

        if (highlightRenderer != null)
        {
            highlightRenderer.RemoveGroup("Movement.Reachable");
            highlightRenderer.RemoveGroup("Movement.Blocked");
            highlightRenderer.RemoveGroup("Movement.Selection");
            highlightRenderer.RemoveGroup("Movement.Unreachable");
        }

        HoverFootprintChanged?.Invoke();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ClearSelection();
        }
    }

    private void OnDisable()
    {
        ClearSelection();
    }
}