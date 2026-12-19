using System;
using NUnit.Framework;
using UnityEngine;

public class UVTTGridGeneratorTests
{
    [Test]
    public void Generate_EmptyGeometry_CreatesOpenGrid()
    {
        BattlefieldGrid grid = Generate(3, 2);

        Assert.That(grid.Width, Is.EqualTo(3));
        Assert.That(grid.Height, Is.EqualTo(2));
        Assert.That(CountWalls(grid), Is.Zero);
        AssertAllTilesWalkable(grid);
    }

    [Test]
    public void Generate_SingleTile_HasNoInternalConnections()
    {
        BattlefieldGrid grid = Generate(1, 1, Wall(0, 0, 1, 1));

        Assert.That(CountWalls(grid), Is.Zero);
        Assert.That(grid.GetTile(new Vector2Int(0, 0)).IsWalkable, Is.True);
    }

    [Test]
    public void Generate_VerticalWall_BlocksOnlyHorizontalConnections()
    {
        BattlefieldGrid grid = Generate(3, 2, Wall(1, 0, 1, 2));

        AssertConnection(grid, 0, 0, 1, 0, true);
        AssertConnection(grid, 0, 1, 1, 1, true);
        AssertConnection(grid, 1, 0, 2, 0, false);
        AssertConnection(grid, 1, 1, 2, 1, false);
        Assert.That(CountWalls(grid), Is.EqualTo(2));
        AssertAllTilesWalkable(grid);
    }

    [Test]
    public void Generate_HorizontalWall_BlocksOnlyVerticalConnections()
    {
        BattlefieldGrid grid = Generate(3, 2, Wall(0, 1, 3, 1));

        for (int x = 0; x < 3; x++)
        {
            AssertConnection(grid, x, 0, x, 1, true);
        }

        Assert.That(CountWalls(grid), Is.EqualTo(3));
        AssertAllTilesWalkable(grid);
    }

    [Test]
    public void Generate_PartialWall_BlocksOnlyIntersectedConnection()
    {
        BattlefieldGrid grid = Generate(3, 3, Wall(1, 0.2, 1, 0.8));

        AssertConnection(grid, 0, 0, 1, 0, true);
        AssertConnection(grid, 0, 1, 1, 1, false);
        Assert.That(CountWalls(grid), Is.EqualTo(1));
    }

    [Test]
    public void Generate_DiagonalWall_BlocksBothConnectionOrientations()
    {
        BattlefieldGrid grid = Generate(2, 2, Wall(0, 0.1, 2, 1.3));

        AssertConnection(grid, 0, 0, 1, 0, true);
        AssertConnection(grid, 1, 0, 1, 1, true);
        AssertConnection(grid, 0, 0, 0, 1, false);
        AssertConnection(grid, 0, 1, 1, 1, false);
        Assert.That(CountWalls(grid), Is.EqualTo(2));
    }

    [Test]
    public void Generate_EndpointTouch_IsBlocked()
    {
        BattlefieldGrid grid = Generate(2, 1, Wall(1, 0.5, 1, 1));

        AssertConnection(grid, 0, 0, 1, 0, true);
        Assert.That(CountWalls(grid), Is.EqualTo(1));
    }

    [Test]
    public void Generate_CollinearOverlap_IsBlocked()
    {
        BattlefieldGrid grid = Generate(2, 1, Wall(0.75, 0.5, 1.25, 0.5));

        AssertConnection(grid, 0, 0, 1, 0, true);
    }

    [Test]
    public void Generate_ParallelOffset_DoesNotBlockConnection()
    {
        BattlefieldGrid grid = Generate(2, 1, Wall(0.5, 0.500278, 1.5, 0.500278));

        AssertConnection(grid, 0, 0, 1, 0, false);
    }

    [Test]
    public void Generate_ZeroLengthSegment_IsIgnored()
    {
        BattlefieldGrid grid = Generate(2, 1, Wall(1, 0.5, 1, 0.5));

        AssertConnection(grid, 0, 0, 1, 0, false);
    }

    [Test]
    public void Generate_OverlappingWalls_DoNotCreateAdditionalBlockedConnections()
    {
        BattlefieldGrid grid = Generate(2, 1,
            Wall(1, 0, 1, 1),
            Wall(1, 0.25, 1, 0.75),
            Wall(1, 1, 1, 0));

        AssertConnection(grid, 0, 0, 1, 0, true);
        Assert.That(CountWalls(grid), Is.EqualTo(1));
    }

    [Test]
    public void Generate_OutsideGeometry_DoesNotBlockInternalConnections()
    {
        BattlefieldGrid grid = Generate(3, 2, Wall(-1, -1, -1, 3));

        Assert.That(CountWalls(grid), Is.Zero);
    }

    [Test]
    public void Generate_OuterBoundaryWalls_DoNotBlockInternalConnections()
    {
        BattlefieldGrid grid = Generate(2, 2,
            Wall(0, 0, 0, 2),
            Wall(0, 2, 2, 2),
            Wall(2, 2, 2, 0),
            Wall(2, 0, 0, 0));

        Assert.That(CountWalls(grid), Is.Zero);
    }

    [Test]
    public void Generate_ClosedGeometry_DoesNotMakeInteriorUnwalkable()
    {
        BattlefieldGrid grid = Generate(3, 3,
            Wall(1, 1, 2, 1),
            Wall(2, 1, 2, 2),
            Wall(2, 2, 1, 2),
            Wall(1, 2, 1, 1));

        Assert.That(CountWalls(grid), Is.EqualTo(4));
        AssertConnection(grid, 1, 1, 0, 1, true);
        AssertConnection(grid, 1, 1, 2, 1, true);
        AssertConnection(grid, 1, 1, 1, 0, true);
        AssertConnection(grid, 1, 1, 1, 2, true);
        AssertAllTilesWalkable(grid);
    }

    [Test]
    public void Generate_SingleColumn_HandlesOnlyVerticalConnections()
    {
        BattlefieldGrid grid = Generate(1, 3, Wall(0, 1, 1, 1));

        AssertConnection(grid, 0, 0, 0, 1, true);
        AssertConnection(grid, 0, 1, 0, 2, false);
        Assert.That(CountWalls(grid), Is.EqualTo(1));
    }

    [Test]
    public void Generate_RepeatedGeneration_ProducesIndependentGrids()
    {
        GridGeometrySegment wall = Wall(1, 0, 1, 1);
        BattlefieldGrid first = Generate(2, 1, wall);
        BattlefieldGrid second = Generate(2, 1, wall);

        first.SetWall(new Vector2Int(0, 0), new Vector2Int(1, 0), false);

        AssertConnection(first, 0, 0, 1, 0, false);
        AssertConnection(second, 0, 0, 1, 0, true);
    }

    [Test]
    public void Generate_UVTTExtractionToGrid_ConvertsYBeforeBlocking()
    {
        UVTTData data = new UVTTData
        {
            Format = 0.3,
            Resolution = new UVTTResolution
            {
                GridType = "square",
                MapSize = new UVTTPoint { X = 3, Y = 4 },
                MapOrigin = new UVTTPoint { X = 0, Y = 0 },
                PixelsPerGrid = 100
            },
            LineOfSight = new[]
            {
                new[]
                {
                    new UVTTPoint { X = 0, Y = 1 },
                    new UVTTPoint { X = 3, Y = 1 }
                }
            }
        };

        BattlefieldGrid grid = UVTTGridGenerator.Generate(
            3, 4, UVTTWallExtractor.Extract(data));

        for (int x = 0; x < 3; x++)
        {
            AssertConnection(grid, x, 2, x, 3, true);
            AssertConnection(grid, x, 0, x, 1, false);
        }

        Assert.That(CountWalls(grid), Is.EqualTo(3));
    }

    [TestCase(0, 2)]
    [TestCase(2, 0)]
    [TestCase(-1, 2)]
    [TestCase(2, -1)]
    public void Generate_InvalidDimensions_Rejects(int width, int height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Generate(width, height));
    }

    private static BattlefieldGrid Generate(
        int width, int height, params GridGeometrySegment[] walls)
    {
        return UVTTGridGenerator.Generate(width, height, walls);
    }

    private static GridGeometrySegment Wall(
        double x1, double y1, double x2, double y2)
    {
        return new GridGeometrySegment(
            new GridGeometryPoint(x1, y1),
            new GridGeometryPoint(x2, y2));
    }

    private static void AssertConnection(
        BattlefieldGrid grid, int x1, int y1, int x2, int y2, bool blocked)
    {
        Vector2Int from = new Vector2Int(x1, y1);
        Vector2Int to = new Vector2Int(x2, y2);

        Assert.That(grid.HasWall(from, to), Is.EqualTo(blocked), $"{from} -> {to}");
        Assert.That(grid.HasWall(to, from), Is.EqualTo(blocked), $"{to} -> {from}");
        Assert.That(grid.IsConnected(from, to), Is.EqualTo(!blocked));
        Assert.That(grid.IsConnected(to, from), Is.EqualTo(!blocked));
    }

    private static void AssertAllTilesWalkable(BattlefieldGrid grid)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Assert.That(grid.GetTile(new Vector2Int(x, y)).IsWalkable, Is.True);
            }
        }
    }

    private static int CountWalls(BattlefieldGrid grid)
    {
        int count = 0;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int tile = new Vector2Int(x, y);

                if (x + 1 < grid.Width &&
                    grid.HasWall(tile, tile + Vector2Int.right))
                {
                    count++;
                }

                if (y + 1 < grid.Height &&
                    grid.HasWall(tile, tile + Vector2Int.up))
                {
                    count++;
                }
            }
        }

        return count;
    }
}
