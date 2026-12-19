using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Battlefield",
    menuName = "Scriptable Objects/Battlefield")]
public class BattlefieldDefinition : ScriptableObject
{
    [Header("Background")]
    [SerializeField] private Sprite background;

    [Header("Grid")]
    [SerializeField] private int width = 1;
    [SerializeField] private int height = 1;
    [SerializeField] private float cellSize = 1f;

    [Header("Terrain")]
    [SerializeField] private List<GridWall> walls = new();
    [SerializeField] private List<Vector2Int> unwalkableTiles = new();

    [Header("Dynamic Background")]
    [SerializeField] private Texture dynamicBackground;
    [SerializeField] private Vector2 defaultDynamicBackgroundSpeed;

    public Sprite Background => background;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;

    public IReadOnlyList<GridWall> Walls => walls;
    public IReadOnlyList<Vector2Int> UnwalkableTiles => unwalkableTiles;

    public Texture DynamicBackground => dynamicBackground;
    public Vector2 DefaultDynamicBackgroundSpeed =>
        defaultDynamicBackgroundSpeed;
}