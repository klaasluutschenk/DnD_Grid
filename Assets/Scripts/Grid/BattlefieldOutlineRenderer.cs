using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class BattlefieldOutlineRenderer : MonoBehaviour
{
    [SerializeField] private Color outlineColor = Color.white;

    [SerializeField, Min(0.001f)]
    private float outlineThickness = 0.08f;

    private readonly List<Vector3> vertices = new(16);
    private readonly List<int> triangles = new(24);
    private readonly List<Color32> colors = new(16);

    private BattlefieldGrid grid;
    private Mesh mesh;

    private Vector2Int? outlinedTile;
    private Vector2Int outlineSize = Vector2Int.one;

    public void Initialize(BattlefieldGrid grid)
    {
        this.grid = grid;

        ConfigureRenderer();

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Battlefield Outline";
            mesh.MarkDynamic();

            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        outlinedTile = null;
        outlineSize = Vector2Int.one;

        Rebuild();
    }

    private void ConfigureRenderer()
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = -4;

        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

        meshRenderer.motionVectorGenerationMode =
            MotionVectorGenerationMode.ForceNoMotion;

        meshRenderer.allowOcclusionWhenDynamic = false;
    }

    public void SetOutline(
        Vector2Int? coordinate,
        int width = 1,
        int height = 1)
    {
        if (grid == null)
        {
            return;
        }

        if (coordinate.HasValue &&
            (!grid.IsInBounds(coordinate.Value) ||
            width <= 0 ||
            height <= 0))
        {
            coordinate = null;
        }

        Vector2Int size = coordinate.HasValue
            ? new Vector2Int(width, height)
            : Vector2Int.one;

        if (outlinedTile == coordinate &&
            outlineSize == size)
        {
            return;
        }

        outlinedTile = coordinate;
        outlineSize = size;

        Rebuild();
    }

    public void ClearOutline()
    {
        SetOutline(null);
    }

    private void Rebuild()
    {
        if (mesh == null)
        {
            return;
        }

        mesh.Clear();

        vertices.Clear();
        triangles.Clear();
        colors.Clear();

        if (grid == null || !outlinedTile.HasValue)
        {
            return;
        }

        if (float.IsNaN(outlineThickness)
            || outlineThickness <= 0f
            || outlineThickness >= grid.CellSize / 2f)
        {
            Debug.LogError(
                "Outline thickness must be greater than zero " +
                "and smaller than half the CellSize."
            );

            return;
        }

        GenerateOutline(outlinedTile.Value);

        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateBounds();
    }

    private void GenerateOutline(Vector2Int coordinate)
    {
        float cellSize = grid.CellSize;
        float halfSize = cellSize / 2f;
        float thickness = outlineThickness;

        float width = outlineSize.x * cellSize;
        float height = outlineSize.y * cellSize;

        Vector2 center = grid.GridToWorld(coordinate);

        Vector2 bottomLeft = center + new Vector2(
            -halfSize,
            halfSize - height);

        Color32 color = outlineColor;

        // Bottom edge.
        AddQuad(
            bottomLeft,
            width,
            thickness,
            color);

        // Top edge.
        AddQuad(
            bottomLeft + new Vector2(
                0f, height - thickness),
            width,
            thickness,
            color);

        // Left edge.
        AddQuad(
            bottomLeft + new Vector2(0f, thickness),
            thickness,
            height - thickness * 2f,
            color);

        // Right edge.
        AddQuad(
            bottomLeft + new Vector2(
                width - thickness,
                thickness),
            thickness,
            height - thickness * 2f,
            color);
    }

    private void AddQuad(
        Vector2 bottomLeft,
        float width,
        float height,
        Color32 color)
    {
        int vertexIndex = vertices.Count;

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(
                bottomLeft.x,
                bottomLeft.y + height,
                0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(
                bottomLeft.x + width,
                bottomLeft.y + height,
                0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(
                bottomLeft.x,
                bottomLeft.y,
                0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(
                bottomLeft.x + width,
                bottomLeft.y,
                0f)));

        colors.Add(color);
        colors.Add(color);
        colors.Add(color);
        colors.Add(color);

        triangles.Add(vertexIndex);
        triangles.Add(vertexIndex + 1);
        triangles.Add(vertexIndex + 2);

        triangles.Add(vertexIndex + 1);
        triangles.Add(vertexIndex + 3);
        triangles.Add(vertexIndex + 2);
    }

    private void OnDestroy()
    {
        if (mesh != null)
        {
            Destroy(mesh);
        }
    }
}