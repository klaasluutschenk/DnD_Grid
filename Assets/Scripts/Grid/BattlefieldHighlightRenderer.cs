using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class BattlefieldHighlightRenderer : MonoBehaviour
{
    private class HighlightGroup
    {
        public readonly HashSet<Vector2Int> Coordinates = new();

        public Color32 Color;
        public int Priority;
        public long UpdateOrder;
    }

    private struct ResolvedHighlight
    {
        public Color32 Color;
        public int Priority;
        public long UpdateOrder;

        public ResolvedHighlight(
            Color32 color,
            int priority,
            long updateOrder)
        {
            Color = color;
            Priority = priority;
            UpdateOrder = updateOrder;
        }
    }

    private readonly List<Vector3> vertices = new();
    private readonly List<int> triangles = new();
    private readonly List<Color32> colors = new();

    private readonly Dictionary<string, HighlightGroup>
        groups = new();

    private readonly HashSet<string>
    hiddenGroupPrefixes = new();

    private readonly Dictionary<Vector2Int, ResolvedHighlight>
        resolvedHighlights = new();

    private readonly Dictionary<Vector2Int, Color32>
        renderedHighlights = new();

    private readonly HashSet<Vector2Int>
        coordinateBuffer = new();

    private BattlefieldGrid grid;
    private Mesh mesh;

    private long updateOrder;

    #region Initialization

    public void Initialize(BattlefieldGrid grid)
    {
        this.grid = grid;

        ConfigureRenderer();

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Battlefield Highlights";
            mesh.MarkDynamic();

            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        groups.Clear();
        hiddenGroupPrefixes.Clear();
        resolvedHighlights.Clear();
        renderedHighlights.Clear();
        coordinateBuffer.Clear();

        updateOrder = 0;

        Rebuild();
    }

    private void ConfigureRenderer()
    {
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        meshRenderer.sortingLayerName = "Default";
        meshRenderer.sortingOrder = -15;

        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

        meshRenderer.motionVectorGenerationMode =
            MotionVectorGenerationMode.ForceNoMotion;

        meshRenderer.allowOcclusionWhenDynamic = false;
    }

    #endregion

    #region Highlight Management

    public void SetGroup(
        string identity,
        IEnumerable<Vector2Int> coordinates,
        Color32 color,
        int priority)
    {
        if (string.IsNullOrEmpty(identity) || grid == null)
        {
            return;
        }

        coordinateBuffer.Clear();

        if (coordinates != null)
        {
            foreach (Vector2Int coordinate in coordinates)
            {
                if (grid.IsInBounds(coordinate))
                {
                    coordinateBuffer.Add(coordinate);
                }
            }
        }

        if (coordinateBuffer.Count == 0)
        {
            RemoveGroup(identity);
            return;
        }

        if (!groups.TryGetValue(identity, out HighlightGroup group))
        {
            group = new HighlightGroup();

            groups.Add(identity, group);
        }
        else if (
            group.Color.Equals(color)
            && group.Priority == priority
            && group.Coordinates.SetEquals(coordinateBuffer))
        {
            return;
        }

        group.Coordinates.Clear();
        group.Coordinates.UnionWith(coordinateBuffer);

        group.Color = color;
        group.Priority = priority;
        group.UpdateOrder = ++updateOrder;

        ResolveHighlights();
    }

    public void SetGroupColor(
        string identity,
        Color32 color)
    {
        if (string.IsNullOrEmpty(identity))
        {
            return;
        }

        if (!groups.TryGetValue(
            identity, out HighlightGroup group))
        {
            return;
        }

        if (group.Color.Equals(color))
        {
            return;
        }

        group.Color = color;

        ResolveHighlights();
    }

    public void RemoveGroup(string identity)
    {
        if (string.IsNullOrEmpty(identity))
        {
            return;
        }

        if (!groups.Remove(identity))
        {
            return;
        }

        ResolveHighlights();
    }

    public void ClearHighlights()
    {
        if (groups.Count == 0)
        {
            return;
        }

        groups.Clear();

        ResolveHighlights();
    }

    public void SetGroupFamilyVisible(
        string prefix,
        bool visible)
    {
        if (string.IsNullOrEmpty(prefix))
        {
            return;
        }

        bool changed = visible
            ? hiddenGroupPrefixes.Remove(prefix)
            : hiddenGroupPrefixes.Add(prefix);

        if (changed)
        {
            ResolveHighlights();
        }
    }

    private bool IsGroupVisible(string identity)
    {
        foreach (string prefix in hiddenGroupPrefixes)
        {
            if (identity.StartsWith(
                prefix, System.StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    #endregion

    #region Highlight Resolution

    private void ResolveHighlights()
    {
        resolvedHighlights.Clear();

        foreach (var entry in groups)
        {
            if (!IsGroupVisible(entry.Key))
            {
                continue;
            }

            HighlightGroup group = entry.Value;

            foreach (Vector2Int coordinate in group.Coordinates)
            {
                if (!resolvedHighlights.TryGetValue(
                    coordinate, out ResolvedHighlight existing))
                {
                    AssignResolvedHighlight(coordinate, group);
                    continue;
                }

                bool hasHigherPriority =
                    group.Priority > existing.Priority;

                bool hasNewerEqualPriority =
                    group.Priority == existing.Priority
                    && group.UpdateOrder > existing.UpdateOrder;

                if (hasHigherPriority || hasNewerEqualPriority)
                {
                    AssignResolvedHighlight(coordinate, group);
                }
            }
        }

        if (HasRenderedHighlightsChanged())
        {
            UpdateRenderedHighlights();
            Rebuild();
        }
    }

    private void AssignResolvedHighlight(
        Vector2Int coordinate,
        HighlightGroup group)
    {
        resolvedHighlights[coordinate] = new ResolvedHighlight(
            group.Color,
            group.Priority,
            group.UpdateOrder
        );
    }

    private bool HasRenderedHighlightsChanged()
    {
        if (renderedHighlights.Count != resolvedHighlights.Count)
        {
            return true;
        }

        foreach (var highlight in resolvedHighlights)
        {
            if (!renderedHighlights.TryGetValue(
                highlight.Key, out Color32 renderedColor))
            {
                return true;
            }

            if (!renderedColor.Equals(highlight.Value.Color))
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateRenderedHighlights()
    {
        renderedHighlights.Clear();

        foreach (var highlight in resolvedHighlights)
        {
            renderedHighlights.Add(
                highlight.Key,
                highlight.Value.Color
            );
        }
    }

    #endregion

    #region Mesh Generation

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

        if (grid == null)
        {
            return;
        }

        foreach (var highlight in renderedHighlights)
        {
            AddTile(highlight.Key, highlight.Value);
        }

        mesh.indexFormat = vertices.Count > 65535
            ? IndexFormat.UInt32
            : IndexFormat.UInt16;

        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateBounds();
    }

    private void AddTile(
        Vector2Int coordinate, Color32 color)
    {
        Vector2 center = grid.GridToWorld(coordinate);

        float halfSize = grid.CellSize / 2f;

        Vector2 bottomLeft = center - new Vector2(
            halfSize,
            halfSize
        );

        AddQuad(
            bottomLeft,
            grid.CellSize,
            grid.CellSize,
            color
        );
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

    #endregion

    private void OnDestroy()
    {
        if (mesh != null)
        {
            Destroy(mesh);
        }
    }
}