using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

public class BattlefieldEditorWindow : EditorWindow
{
    private BattlefieldGrid grid;
    private List<GridGeometrySegment> wallSegments;
    private string battlefieldName;
    private bool showGrid = true;
    private bool showOriginalGeometry = true;
    private bool showGeneratedWalls = true;

    private const string LastImportKey =
    "TalesOfCourage.BattlefieldEditor.LastImport";

    private void OnEnable()
    {
        SceneView.duringSceneGui += DrawScene;

        string lastImport = SessionState.GetString(LastImportKey, "");

        if (File.Exists(lastImport))
        {
            LoadUVTT(lastImport);
        }
    } 

    private void OnDisable()
    {
        SceneView.duringSceneGui -= DrawScene;
        SceneView.RepaintAll();
    }


    [MenuItem("Tools/Tales of Courage/Battlefield Editor")]
    public static void Open()
    {
        GetWindow<BattlefieldEditorWindow>("Battlefield Editor");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField(
            "Battlefield Editor",
            EditorStyles.boldLabel);

        if (GUILayout.Button("Import UVTT"))
        {
            ImportUVTT();
        }

        if (grid != null)
        {
            EditorGUILayout.Space();

            EditorGUI.BeginChangeCheck();

            showGrid = EditorGUILayout.Toggle(
                "Show Grid", showGrid);

            showOriginalGeometry = EditorGUILayout.Toggle(
                "Show UVTT Geometry", showOriginalGeometry);

            showGeneratedWalls = EditorGUILayout.Toggle(
                "Show Generated Walls", showGeneratedWalls);

            if (EditorGUI.EndChangeCheck())
            {
                SceneView.RepaintAll();
            }
        }
    }

    private void ImportUVTT()
    {
        string filePath = EditorUtility.OpenFilePanel(
            "Select UVTT File", "", "uvtt");

        if (!string.IsNullOrEmpty(filePath))
        {
            LoadUVTT(filePath);
        }
    }

    private void LoadUVTT(string filePath)
    {
        string json = File.ReadAllText(filePath);
        UVTTData data = JsonConvert.DeserializeObject<UVTTData>(json);

        var importedSegments = UVTTWallExtractor.Extract(data);

        var importedGrid = UVTTGridGenerator.Generate(
            (int)data.Resolution.MapSize.X,
            (int)data.Resolution.MapSize.Y,
            importedSegments);

        grid = importedGrid;
        wallSegments = importedSegments;
        battlefieldName = Path.GetFileNameWithoutExtension(filePath);

        SessionState.SetString(LastImportKey, filePath);

        SceneView.RepaintAll();
    }

    private void DrawScene(SceneView sceneView)
    {
        if (grid == null)
        {
            return;
        }

        if (Event.current.type == EventType.MouseMove ||
            Event.current.type == EventType.KeyDown ||
            Event.current.type == EventType.KeyUp)
        {
            sceneView.Repaint();
        }

        if (Event.current.type != EventType.Repaint)
        {
            return;
        }

        if (showGrid)
        {
            DrawGrid();
        }

        if (showOriginalGeometry)
        {
            DrawOriginalGeometry();
        }

        if (showGeneratedWalls)
        {
            DrawGeneratedWalls();
        }

        DrawMousePreview();
    }

    private Vector3 GridPointToWorld(double x, double y)
    {
        return new Vector3(
            grid.Origin.x + (float)x * grid.CellSize,
            grid.Origin.y + (float)y * grid.CellSize,
            0f);
    }

    private void DrawGrid()
    {
        using (new Handles.DrawingScope(
            new Color(1f, 0.85f, 0.3f, 0.75f)))
        {
            for (int x = 0; x <= grid.Width; x++)
            {
                Handles.DrawLine(
                    GridPointToWorld(x, 0),
                    GridPointToWorld(x, grid.Height),
                    1);
            }

            for (int y = 0; y <= grid.Height; y++)
            {
                Handles.DrawLine(
                    GridPointToWorld(0, y),
                    GridPointToWorld(grid.Width, y),
                    1);
            }
        }
    }

    private void DrawOriginalGeometry()
    {
        using (new Handles.DrawingScope(Color.cyan))
        {
            foreach (GridGeometrySegment wall in wallSegments)
            {
                Handles.DrawLine(
                    GridPointToWorld(wall.Start.X, wall.Start.Y),
                    GridPointToWorld(wall.End.X, wall.End.Y),
                    2.5f);
            }
        }
    }

    private void DrawGeneratedWalls()
    {
        using (new Handles.DrawingScope(Color.red))
        {
            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    Vector2Int tile = new Vector2Int(x, y);

                    // Vertical wall.
                    if (x + 1 < grid.Width &&
                        grid.HasWall(tile, tile + Vector2Int.right))
                    {
                        Handles.DrawLine(
                            GridPointToWorld(x + 1, y),
                            GridPointToWorld(x + 1, y + 1),
                            3f);
                    }

                    // Horizontal wall.
                    if (y + 1 < grid.Height &&
                        grid.HasWall(tile, tile + Vector2Int.up))
                    {
                        Handles.DrawLine(
                            GridPointToWorld(x, y + 1),
                            GridPointToWorld(x + 1, y + 1),
                            3f);
                    }
                }
            }
        }
    }

    private bool TryGetMouseGridPosition(out Vector2 position)
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(
            Event.current.mousePosition);

        Plane plane = new Plane(
            Vector3.forward, Vector3.zero);

        if (!plane.Raycast(ray, out float distance))
        {
            position = default;
            return false;
        }

        Vector3 worldPosition = ray.GetPoint(distance);

        position =
            ((Vector2)worldPosition - grid.Origin) / grid.CellSize;

        return position.x >= 0 &&
               position.x < grid.Width &&
               position.y >= 0 &&
               position.y < grid.Height;
    }

    private void DrawMousePreview()
    {
        if (!TryGetHoveredConnection(
            out Vector2Int from, out Vector2Int to))
        {
            return;
        }

        using (new Handles.DrawingScope(
            Event.current.control ? Color.white : Color.green))
        {
            if (from.x != to.x)
            {
                int x = Mathf.Max(from.x, to.x);

                Handles.DrawLine(
                    GridPointToWorld(x, from.y),
                    GridPointToWorld(x, from.y + 1),
                    4f);
            }
            else
            {
                int y = Mathf.Max(from.y, to.y);

                Handles.DrawLine(
                    GridPointToWorld(from.x, y),
                    GridPointToWorld(from.x + 1, y),
                    4f);
            }
        }
    }

    private bool TryGetHoveredConnection(
        out Vector2Int from,
        out Vector2Int to)
    {
        from = default;
        to = default;

        if (!TryGetMouseGridPosition(out Vector2 position))
        {
            return false;
        }

        from = Vector2Int.FloorToInt(position);
        to = from;

        Vector2 localPosition = position - from;

        float closestDistance = Event.current.control
            ? 0.25f
            : float.PositiveInfinity;

        ConsiderEdge(from, Vector2Int.left,
            localPosition.x, ref to, ref closestDistance);

        ConsiderEdge(from, Vector2Int.right,
            1f - localPosition.x, ref to, ref closestDistance);

        ConsiderEdge(from, Vector2Int.down,
            localPosition.y, ref to, ref closestDistance);

        ConsiderEdge(from, Vector2Int.up,
            1f - localPosition.y, ref to, ref closestDistance);

        return from != to;
    }

    private void ConsiderEdge(
        Vector2Int tile,
        Vector2Int direction,
        float distance,
        ref Vector2Int closestTile,
        ref float closestDistance)
    {
        Vector2Int neighbor = tile + direction;

        if (!grid.IsValidConnection(tile, neighbor) ||
            distance >= closestDistance)
        {
            return;
        }

        if (Event.current.control &&
            !grid.HasWall(tile, neighbor))
        {
            return;
        }

        closestDistance = distance;
        closestTile = neighbor;
    }
}