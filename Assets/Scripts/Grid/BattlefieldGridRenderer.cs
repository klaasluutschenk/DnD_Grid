using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class BattlefieldGridRenderer : MonoBehaviour
{
    public bool ShowInaccessibleTiles { get; private set; }

    [SerializeField, Min(0.001f)]
    private float lineThickness = 0.02f;

    private readonly List<Vector3> vertices = new();
    private readonly List<int> triangles = new();

    private BattlefieldGrid grid;
    private Mesh mesh;

    public void Initialize(BattlefieldGrid grid)
    {
        this.grid = grid;

        ConfigureRenderer();

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Battlefield Grid";

            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        Rebuild();
    }
    private void ConfigureRenderer()
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = -10;

        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

        meshRenderer.motionVectorGenerationMode =
            MotionVectorGenerationMode.ForceNoMotion;

        meshRenderer.allowOcclusionWhenDynamic = false;
    }

    public void Rebuild()
    {
        if (grid == null || mesh == null)
        {
            return;
        }

        mesh.Clear();

        if (float.IsNaN(lineThickness)
            || lineThickness <= 0f
            || lineThickness >= grid.CellSize)
        {
            Debug.LogError(
                "Grid line thickness must be greater than zero " +
                "and smaller than CellSize."
            );

            return;
        }

        vertices.Clear();
        triangles.Clear();

        GenerateVerticalEdges();
        GenerateHorizontalEdges();
        GenerateIntersections();

        mesh.indexFormat = vertices.Count > 65535
            ? IndexFormat.UInt32
            : IndexFormat.UInt16;

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateBounds();
    }

    private void GenerateVerticalEdges()
    {
        float halfThickness = lineThickness / 2f;
        float segmentLength = grid.CellSize - lineThickness;

        for (int x = 0; x <= grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                GridTile left = grid.GetTile(
                    new Vector2Int(x - 1, y));

                GridTile right = grid.GetTile(
                    new Vector2Int(x, y));

                if (!ShouldRenderEdge(left, right))
                {
                    continue;
                }

                float worldX = grid.Origin.x + x * grid.CellSize;
                float worldY = grid.Origin.y + y * grid.CellSize;

                AddQuad(
                    new Vector2(
                        worldX - halfThickness,
                        worldY + halfThickness
                    ),
                    lineThickness,
                    segmentLength
                );
            }
        }
    }

    private void GenerateHorizontalEdges()
    {
        float halfThickness = lineThickness / 2f;
        float segmentLength = grid.CellSize - lineThickness;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y <= grid.Height; y++)
            {
                GridTile below = grid.GetTile(
                    new Vector2Int(x, y - 1));

                GridTile above = grid.GetTile(
                    new Vector2Int(x, y));

                if (!ShouldRenderEdge(below, above))
                {
                    continue;
                }

                float worldX = grid.Origin.x + x * grid.CellSize;
                float worldY = grid.Origin.y + y * grid.CellSize;

                AddQuad(
                    new Vector2(
                        worldX + halfThickness,
                        worldY - halfThickness
                    ),
                    segmentLength,
                    lineThickness
                );
            }
        }
    }

    private void GenerateIntersections()
    {
        float halfThickness = lineThickness / 2f;

        for (int x = 0; x <= grid.Width; x++)
        {
            for (int y = 0; y <= grid.Height; y++)
            {
                if (!ShouldRenderIntersection(x, y))
                {
                    continue;
                }

                float worldX = grid.Origin.x + x * grid.CellSize;
                float worldY = grid.Origin.y + y * grid.CellSize;

                AddQuad(
                    new Vector2(
                        worldX - halfThickness,
                        worldY - halfThickness
                    ),
                    lineThickness,
                    lineThickness
                );
            }
        }
    }

    private bool ShouldRenderEdge(GridTile first, GridTile second)
    {
        return ShowInaccessibleTiles
            || (first != null && first.IsWalkable)
            || (second != null && second.IsWalkable);
    }

    private void AddQuad(Vector2 bottomLeft, float width, float height)
    {
        int vertexIndex = vertices.Count;

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(bottomLeft.x, bottomLeft.y + height, 0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(bottomLeft.x + width, bottomLeft.y + height, 0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(bottomLeft.x, bottomLeft.y, 0f)));

        vertices.Add(transform.InverseTransformPoint(
            new Vector3(bottomLeft.x + width, bottomLeft.y, 0f)));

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

    private bool IsWalkableTile(int x, int y)
    {
        GridTile tile = grid.GetTile(new Vector2Int(x, y));

        return tile != null && tile.IsWalkable;
    }

    private bool ShouldRenderIntersection(int x, int y)
    {
        return ShowInaccessibleTiles
            || IsWalkableTile(x - 1, y - 1)
            || IsWalkableTile(x - 1, y)
            || IsWalkableTile(x, y - 1)
            || IsWalkableTile(x, y);
    }

    public void SetShowInaccessibleTiles(bool show)
    {
        if (ShowInaccessibleTiles == show)
        {
            return;
        }

        ShowInaccessibleTiles = show;

        Rebuild();
    }
}