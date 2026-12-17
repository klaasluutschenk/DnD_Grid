using NUnit.Framework;
using UnityEngine;

public class StoredAreaCollectionTests
{
    private BattlefieldGrid grid;
    private StoredAreaCollection collection;

    private Color32[] palette;

    [SetUp]
    public void SetUp()
    {
        grid = new BattlefieldGrid(9, 9);

        palette = new Color32[]
        {
            new Color32(166, 51, 230, 102),
            new Color32(255, 0, 0, 102),
            new Color32(0, 255, 0, 102)
        };

        collection =
            new StoredAreaCollection(grid, palette);
    }

    [Test]
    public void AddArea_StoresIndependentCoordinates()
    {
        var coordinates = AreaCalculator.CalculateRadius(
            grid, new Vector2Int(4, 4), 1);

        StoredArea area =
            collection.AddArea(coordinates);

        coordinates.Clear();

        Assert.AreEqual(1, collection.Areas.Count);
        Assert.AreEqual(5, area.Coordinates.Count);

        Assert.IsTrue(
            area.Contains(new Vector2Int(4, 4)));
    }

    [Test]
    public void AddArea_RejectsEmptyOrInvalidCoordinates()
    {
        Assert.IsNull(collection.AddArea(null));

        Assert.IsNull(collection.AddArea(
            new Vector2Int[0]));

        Assert.IsNull(collection.AddArea(
            new Vector2Int[]
            {
                new Vector2Int(-1, 0)
            }));

        Assert.IsEmpty(collection.Areas);
    }

    [Test]
    public void AddArea_FiltersDuplicatesAndOutsideTiles()
    {
        StoredArea area = collection.AddArea(
            new Vector2Int[]
            {
                Vector2Int.zero,
                Vector2Int.zero,
                Vector2Int.one,
                new Vector2Int(-1, 0)
            });

        Assert.AreEqual(2, area.Coordinates.Count);
    }

    [Test]
    public void Overlap_ReturnsNewestArea()
    {
        StoredArea first = collection.AddArea(
            new[] { Vector2Int.zero });

        StoredArea second = collection.AddArea(
            new[] { Vector2Int.zero });

        Assert.AreNotEqual(first.Id, second.Id);

        Assert.AreSame(
            second,
            collection.GetAreaAt(Vector2Int.zero));
    }

    [Test]
    public void RemoveArea_RevealsPreviousArea()
    {
        StoredArea first = collection.AddArea(
            new[] { Vector2Int.zero });

        StoredArea second = collection.AddArea(
            new[] { Vector2Int.zero });

        Assert.AreSame(
            second,
            collection.RemoveAreaAt(Vector2Int.zero));

        Assert.AreSame(
            first,
            collection.GetAreaAt(Vector2Int.zero));

        Assert.AreEqual(1, collection.Areas.Count);
    }

    [Test]
    public void CycleColor_IsRememberedForNewAreas()
    {
        StoredArea first = collection.AddArea(
            new[] { Vector2Int.zero });

        StoredArea second = collection.AddArea(
            new[] { Vector2Int.one });

        collection.CycleColorAt(Vector2Int.zero, 1);

        StoredArea third = collection.AddArea(
            new[] { Vector2Int.right });

        Assert.AreEqual(1, first.ColorIndex);
        Assert.AreEqual(0, second.ColorIndex);
        Assert.AreEqual(1, third.ColorIndex);

        Assert.AreEqual(
            palette[1], collection.SelectedColor);

        Assert.AreEqual(
            palette[1], collection.GetColor(first));
    }

    [Test]
    public void CycleColor_WrapsBackwards()
    {
        StoredArea area = collection.AddArea(
            new[] { Vector2Int.zero });

        collection.CycleColorAt(Vector2Int.zero, -1);

        Assert.AreEqual(2, area.ColorIndex);
    }

    [Test]
    public void CycleColor_WrapsForwards()
    {
        StoredArea area = collection.AddArea(
            new[] { Vector2Int.zero });

        collection.CycleColorAt(Vector2Int.zero, -1);
        collection.CycleColorAt(Vector2Int.zero, 1);

        Assert.AreEqual(0, area.ColorIndex);
    }

    [Test]
    public void CycleColor_DoesNotChangePlacementOrder()
    {
        StoredArea first = collection.AddArea(
            new[]
            {
                Vector2Int.zero,
                Vector2Int.one
            });

        StoredArea second = collection.AddArea(
            new[] { Vector2Int.one });

        collection.CycleColorAt(Vector2Int.zero, 1);

        Assert.AreEqual(1, first.ColorIndex);

        Assert.AreSame(
            second,
            collection.GetAreaAt(Vector2Int.one));
    }

    [Test]
    public void EmptyTileOperations_DoNothing()
    {
        Assert.IsNull(
            collection.GetAreaAt(Vector2Int.zero));

        Assert.IsNull(
            collection.RemoveAreaAt(Vector2Int.zero));

        Assert.IsNull(
            collection.CycleColorAt(Vector2Int.zero, 1));

        Assert.AreEqual(0, collection.SelectedColorIndex);
    }

    [Test]
    public void Clear_RemovesAreasWithoutResettingColor()
    {
        StoredArea first = collection.AddArea(
            new[] { Vector2Int.zero });

        collection.CycleColorAt(Vector2Int.zero, 1);

        collection.Clear();

        Assert.IsEmpty(collection.Areas);

        StoredArea second = collection.AddArea(
            new[] { Vector2Int.zero });

        Assert.AreEqual(1, second.ColorIndex);
        Assert.Greater(second.Id, first.Id);
    }
}