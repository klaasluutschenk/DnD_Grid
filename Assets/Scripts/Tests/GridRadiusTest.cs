using System.Collections.Generic;
using UnityEngine;

public class GridRadiusTest : MonoBehaviour
{
    [Header("Radius Settings")]
    [SerializeField, Range(0, 20)]
    private int radius = 0;

    [SerializeField]
    private Color previewColor =
        new Color(0f, 0f, 1f, 0.4f);

    [Header("Stored Area Colors")]
    [SerializeField]
    private Color32[] palette =
    {
        new Color32(166, 51, 230, 102),
        new Color32(255, 0, 0, 102),
        new Color32(255, 128, 0, 102),
        new Color32(0, 255, 0, 102),
        new Color32(0, 180, 255, 102),
        new Color32(255, 255, 0, 102)
    };

    private const string PreviewIdentity =
        "Radius.Preview";

    public const string StoredAreaPrefix =
        "StoredArea.";

    public bool IsRadiusActive =>
        isActiveAndEnabled &&
        grid != null &&
        !requireFreshInput &&
        Application.isFocused &&
        Input.GetKey(KeyCode.R) &&
        !Input.GetKey(KeyCode.LeftShift);

    private BattlefieldGrid grid;
    private BattlefieldPointer battlefieldPointer;
    private BattlefieldHighlightRenderer highlightRenderer;

    private StoredAreaCollection storedAreas;

    private Vector2Int? dragStart;
    private bool rectangularDrag;
    private bool requireFreshInput;

    private Vector2Int? previewStart;
    private Vector2Int? previewEnd;
    private int previewRadius;

    private List<Vector2Int> previewCoordinates;

    public void Initialize(
        BattlefieldGrid grid,
        BattlefieldPointer battlefieldPointer,
        BattlefieldHighlightRenderer highlightRenderer)
    {
        this.grid = grid;
        this.battlefieldPointer = battlefieldPointer;
        this.highlightRenderer = highlightRenderer;

        storedAreas =
            new StoredAreaCollection(grid, palette);
    }

    private void Update()
    {
        if (grid == null ||
            battlefieldPointer == null ||
            highlightRenderer == null)
        {
            return;
        }

        if (!Application.isFocused)
        {
            CancelInteraction();
            return;
        }

        if (!Input.GetKey(KeyCode.R))
        {
            requireFreshInput = false;

            radius = 0;

            CancelInteraction();
            return;
        }

        if (requireFreshInput ||
            Input.GetKey(KeyCode.LeftShift))
        {
            CancelInteraction();
            return;
        }

        GridTile tile =
            battlefieldPointer.GetCurrentTile();

        if (tile == null)
        {
            CancelInteraction();
            return;
        }

        Vector2Int coordinate = tile.Coordinates;

        if (dragStart.HasValue)
        {
            HandleDragging(coordinate);
            return;
        }

        float scroll = Input.mouseScrollDelta.y;

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            ClearStoredAreas();
            return;
        }

        bool recoloring =
            Input.GetKey(KeyCode.LeftControl) ||
            Input.GetKey(KeyCode.RightControl);

        if (recoloring)
        {
            ClearPreview();

            if (scroll != 0f)
            {
                RecolorArea(coordinate, scroll);
            }

            return;
        }

        if (scroll != 0f)
        {
            AdjustRadius(scroll);
        }

        UpdatePreview(coordinate);

        if (Input.GetMouseButtonDown(1))
        {
            RemoveArea(coordinate);
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            dragStart = coordinate;
            rectangularDrag = false;
        }
    }

    private void AdjustRadius(float scroll)
    {
        int direction = scroll > 0f ? 1 : -1;

        int newRadius = Mathf.Clamp(
            radius + direction, 0, 20);

        if (newRadius == radius)
        {
            return;
        }

        radius = newRadius;

        Debug.Log($"Radius: {radius}");
    }

    private void HandleDragging(Vector2Int coordinate)
    {
        Vector2Int start = dragStart.Value;

        if (radius == 0 && coordinate != start)
        {
            rectangularDrag = true;
        }

        if (rectangularDrag)
        {
            UpdatePreview(start, coordinate);
        }
        else
        {
            UpdatePreview(start);
        }

        if (Input.GetMouseButtonUp(0))
        {
            StorePreview();

            dragStart = null;
            rectangularDrag = false;

            UpdatePreview(coordinate);
        }
        else if (!Input.GetMouseButton(0))
        {
            CancelInteraction();
        }
    }

    private void UpdatePreview(
        Vector2Int start,
        Vector2Int? end = null)
    {
        if (previewCoordinates != null &&
            previewStart == start &&
            previewEnd == end &&
            previewRadius == radius)
        {
            return;
        }

        previewStart = start;
        previewEnd = end;
        previewRadius = radius;

        if (end.HasValue)
        {
            previewCoordinates =
                AreaCalculator.CalculateRectangle(
                    grid, start, end.Value);
        }
        else
        {
            previewCoordinates =
                AreaCalculator.CalculateRadius(
                    grid, start, radius);
        }

        highlightRenderer.SetGroup(
            PreviewIdentity,
            previewCoordinates,
            previewColor,
            3);
    }

    private void StorePreview()
    {
        if (previewCoordinates == null)
        {
            return;
        }

        StoredArea area =
            storedAreas.AddArea(previewCoordinates);

        if (area == null)
        {
            return;
        }

        highlightRenderer.SetGroup(
            GetIdentity(area),
            area.Coordinates,
            storedAreas.GetColor(area),
            1);
    }

    private void RemoveArea(Vector2Int coordinate)
    {
        StoredArea area =
            storedAreas.RemoveAreaAt(coordinate);

        if (area == null)
        {
            return;
        }

        highlightRenderer.RemoveGroup(
            GetIdentity(area));
    }

    private void RecolorArea(
        Vector2Int coordinate,
        float scroll)
    {
        int direction = scroll > 0f ? 1 : -1;

        StoredArea area = storedAreas.CycleColorAt(
            coordinate, direction);

        if (area == null)
        {
            return;
        }

        highlightRenderer.SetGroupColor(
            GetIdentity(area),
            storedAreas.GetColor(area));
    }

    private void ClearStoredAreas()
    {
        foreach (StoredArea area in storedAreas.Areas)
        {
            highlightRenderer.RemoveGroup(
                GetIdentity(area));
        }

        storedAreas.Clear();
    }

    private void ClearPreview()
    {
        if (previewCoordinates == null)
        {
            return;
        }

        previewCoordinates = null;
        previewStart = null;
        previewEnd = null;

        if (highlightRenderer != null)
        {
            highlightRenderer.RemoveGroup(
                PreviewIdentity);
        }
    }

    private void CancelInteraction()
    {
        dragStart = null;
        rectangularDrag = false;

        ClearPreview();
    }

    private string GetIdentity(StoredArea area)
    {
        return $"{StoredAreaPrefix}{area.Id}";
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            requireFreshInput = true;

            radius = 0;

            CancelInteraction();
        }
    }

    private void OnDisable()
    {
        requireFreshInput = true;

        radius = 0;

        CancelInteraction();
    }
}