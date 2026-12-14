using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MeshTest : MonoBehaviour
{
    private readonly List<Vector3> vertices = new();
    private readonly List<int> triangles = new();

    private Mesh mesh;

    private void Start()
    {
        mesh = new Mesh();
        mesh.name = "Test Mesh";

        for (int x = 0; x < 11; x++)
        {
            AddQuad(new Vector2(x, 0f), 0.02f, 10f);
        }

        for (int y = 0; y < 11; y++)
        {
            AddQuad(new Vector2(0f, y), 10f, 0.02f);
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;

        Debug.Log($"Vertices: {mesh.vertexCount}");
        Debug.Log($"Triangles: {triangles.Count / 3}");
    }

    private void AddQuad(Vector2 bottomLeft, float width, float height)
    {
        int vertexIndex = vertices.Count;

        vertices.Add(new Vector3(bottomLeft.x, bottomLeft.y + height, 0f));
        vertices.Add(new Vector3(bottomLeft.x + width, bottomLeft.y + height, 0f));
        vertices.Add(new Vector3(bottomLeft.x, bottomLeft.y, 0f));
        vertices.Add(new Vector3(bottomLeft.x + width, bottomLeft.y, 0f));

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