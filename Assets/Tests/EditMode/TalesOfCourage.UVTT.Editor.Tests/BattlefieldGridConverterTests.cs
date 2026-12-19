using System;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;

public class BattlefieldGridConverterTests
{
    private BattlefieldDefinition definition;
    private SerializedObject serializedDefinition;

    [SetUp]
    public void SetUp()
    {
        definition =
            ScriptableObject.CreateInstance<BattlefieldDefinition>();

        serializedDefinition = new SerializedObject(definition);

        serializedDefinition.FindProperty("width").intValue = 5;
        serializedDefinition.FindProperty("height").intValue = 4;
        serializedDefinition.FindProperty("cellSize").floatValue = 1f;

        ApplyChanges();
    }

    [TearDown]
    public void TearDown()
    {
        serializedDefinition.Dispose();
        UnityEngine.Object.DestroyImmediate(definition);
    }

    #region Helpers

    private void ApplyChanges()
    {
        serializedDefinition.ApplyModifiedPropertiesWithoutUndo();
    }

    private void AddWall(Vector2Int from, Vector2Int to)
    {
        SerializedProperty walls =
            serializedDefinition.FindProperty("walls");

        int index = walls.arraySize;
        walls.arraySize++;

        SerializedProperty wall = walls.GetArrayElementAtIndex(index);

        wall.FindPropertyRelative("from").vector2IntValue = from;
        wall.FindPropertyRelative("to").vector2IntValue = to;

        ApplyChanges();
    }

    private void AddUnwalkableTile(Vector2Int coordinates)
    {
        SerializedProperty tiles =
            serializedDefinition.FindProperty("unwalkableTiles");

        int index = tiles.arraySize;
        tiles.arraySize++;

        tiles.GetArrayElementAtIndex(index).vector2IntValue = coordinates;

        ApplyChanges();
    }

    #endregion

    #region Grid Creation

    [TestCase(0.5f)]
    [TestCase(1f)]
    [TestCase(2f)]
    public void CreateGrid_UsesDefinitionDimensions(float cellSize)
    {
        serializedDefinition.FindProperty("cellSize").floatValue =
            cellSize;

        ApplyChanges();

        BattlefieldGrid grid =
            BattlefieldGridConverter.CreateGrid(definition);

        Assert.That(grid.Width, Is.EqualTo(5));
        Assert.That(grid.Height, Is.EqualTo(4));
        Assert.That(grid.CellSize, Is.EqualTo(cellSize));
    }

    [Test]
    public void CreateGrid_AppliesStoredTerrain()
    {
        Vector2Int from = new Vector2Int(1, 1);
        Vector2Int to = new Vector2Int(2, 1);
        Vector2Int blockedTile = new Vector2Int(3, 3);

        AddWall(from, to);
        AddUnwalkableTile(blockedTile);

        BattlefieldGrid grid =
            BattlefieldGridConverter.CreateGrid(definition);

        Assert.That(grid.HasWall(from, to), Is.True);
        Assert.That(grid.HasWall(to, from), Is.True);

        Assert.That(grid.GetTile(blockedTile).IsWalkable, Is.False);

        Assert.That(grid.GetTile(Vector2Int.zero).IsWalkable, Is.True);

        Assert.That(grid.HasWall(Vector2Int.zero, Vector2Int.right),
            Is.False);
    }

    [Test]
    public void CreateGrid_CreatesIndependentInstances()
    {
        Vector2Int from = new Vector2Int(1, 1);
        Vector2Int to = new Vector2Int(2, 1);
        Vector2Int blockedTile = new Vector2Int(3, 3);

        AddWall(from, to);
        AddUnwalkableTile(blockedTile);

        BattlefieldGrid first =
            BattlefieldGridConverter.CreateGrid(definition);

        first.SetWall(from, to, false);
        first.GetTile(blockedTile).IsWalkable = true;

        BattlefieldGrid second =
            BattlefieldGridConverter.CreateGrid(definition);

        Assert.That(first.HasWall(from, to), Is.False);
        Assert.That(first.GetTile(blockedTile).IsWalkable, Is.True);

        Assert.That(second.HasWall(from, to), Is.True);
        Assert.That(second.GetTile(blockedTile).IsWalkable, Is.False);

        Assert.That(definition.Walls.Count, Is.EqualTo(1));
        Assert.That(definition.UnwalkableTiles.Count, Is.EqualTo(1));
    }

    #endregion

    #region Validation

    [Test]
    public void CreateGrid_NullDefinition_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
        {
            BattlefieldGridConverter.CreateGrid(null);
        });
    }

    [TestCase(1, 1, 1, 1)]
    [TestCase(1, 1, 2, 2)]
    [TestCase(4, 1, 5, 1)]
    public void CreateGrid_InvalidWall_ThrowsException(
        int fromX, int fromY, int toX, int toY)
    {
        AddWall(
            new Vector2Int(fromX, fromY),
            new Vector2Int(toX, toY));

        Assert.Throws<ArgumentException>(() =>
        {
            BattlefieldGridConverter.CreateGrid(definition);
        });
    }

    [TestCase(-1, 0)]
    [TestCase(5, 0)]
    public void CreateGrid_InvalidTerrain_ThrowsException(int x, int y)
    {
        AddUnwalkableTile(new Vector2Int(x, y));

        Assert.Throws<ArgumentException>(() =>
        {
            BattlefieldGridConverter.CreateGrid(definition);
        });
    }

    #endregion
}