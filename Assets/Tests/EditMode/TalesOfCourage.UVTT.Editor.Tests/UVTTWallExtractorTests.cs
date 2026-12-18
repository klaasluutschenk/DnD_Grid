using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public class UVTTWallExtractorTests
{
    [Test]
    public void Extract_EmptyWallCollection_ReturnsNoSegments()
    {
        Assert.That(UVTTWallExtractor.Extract(CreateMap()), Is.Empty);
    }

    [Test]
    public void Extract_TwoPoints_ReturnsOneConvertedSegment()
    {
        UVTTData data = CreateMap(new[] { Point(1, 2), Point(4, 5) });
        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(1));
        AssertSegment(segments[0], 1, 16, 4, 13);
    }

    [Test]
    public void Extract_OpenPath_ConnectsConsecutivePointsOnly()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1, 2), Point(4, 2), Point(4, 5), Point(7, 5)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(3));
        AssertSegment(segments[0], 1, 16, 4, 16);
        AssertSegment(segments[1], 4, 16, 4, 13);
        AssertSegment(segments[2], 4, 13, 7, 13);
    }

    [Test]
    public void Extract_ExplicitlyClosedPath_IncludesClosingSegmentOnce()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1, 2), Point(4, 2), Point(4, 5), Point(1, 2)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(3));
        AssertSegment(segments[2], 4, 13, 1, 16);
    }

    [Test]
    public void Extract_MultiplePaths_DoesNotConnectSeparatePaths()
    {
        UVTTData data = CreateMap(
            new[] { Point(0, 0), Point(1, 0) },
            new[] { Point(8, 8), Point(9, 8), Point(9, 9) });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(3));
        AssertSegment(segments[0], 0, 18, 1, 18);
        AssertSegment(segments[1], 8, 10, 9, 10);
        AssertSegment(segments[2], 9, 10, 9, 9);
    }

    [Test]
    public void Extract_DuplicatesAtStartMiddleAndEnd_SkipsOnlyZeroLengthSegments()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1, 2), Point(1, 2), Point(3, 2),
            Point(3, 2), Point(5, 2), Point(5, 2)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(2));
        AssertSegment(segments[0], 1, 16, 3, 16);
        AssertSegment(segments[1], 3, 16, 5, 16);
    }

    [Test]
    public void Extract_AllPointsIdentical_ReturnsNoSegments()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1, 2), Point(1, 2), Point(1, 2)
        });

        Assert.That(UVTTWallExtractor.Extract(data), Is.Empty);
    }

    [Test]
    public void Extract_RepeatedNonConsecutivePoint_PreservesBothSegments()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1, 2), Point(4, 2), Point(1, 2)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(2));
        AssertSegment(segments[0], 1, 16, 4, 16);
        AssertSegment(segments[1], 4, 16, 1, 16);
    }

    [Test]
    public void Extract_FractionalCoordinates_PreservesPrecision()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(0.000278, 1.25), Point(12.875, 17.999722)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(1));
        AssertSegment(segments[0], 0.000278, 16.75, 12.875, 0.000278);
    }

    [Test]
    public void Extract_VeryCloseButDistinctPoints_PreservesSegment()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(1.0, 2), Point(1.0000000001, 2)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(1));
        Assert.That(segments[0].Start.X, Is.Not.EqualTo(segments[0].End.X));
    }

    [Test]
    public void Extract_MapBoundary_UsesMapHeightNotWidth()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(0, 0), Point(30, 18)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(1));
        AssertSegment(segments[0], 0, 18, 30, 0);
    }

    [Test]
    public void Extract_OutsideMapCoordinates_DoesNotClampGeometry()
    {
        UVTTData data = CreateMap(new[]
        {
            Point(-0.25, -0.5), Point(30.25, 18.5)
        });

        List<GridGeometrySegment> segments = UVTTWallExtractor.Extract(data);

        Assert.That(segments.Count, Is.EqualTo(1));
        AssertSegment(segments[0], -0.25, 18.5, 30.25, -0.5);
    }

    [Test]
    public void Extract_DoesNotMutateSourceCoordinates()
    {
        UVTTPoint first = Point(1.25, 2.75);
        UVTTPoint second = Point(3.5, 4.25);
        UVTTData data = CreateMap(new[] { first, second });

        UVTTWallExtractor.Extract(data);
        List<GridGeometrySegment> secondResult = UVTTWallExtractor.Extract(data);

        Assert.That(first.X, Is.EqualTo(1.25));
        Assert.That(first.Y, Is.EqualTo(2.75));
        Assert.That(second.X, Is.EqualTo(3.5));
        Assert.That(second.Y, Is.EqualTo(4.25));
        AssertSegment(secondResult[0], 1.25, 15.25, 3.5, 13.75);
    }

    [Test]
    public void Extract_InvalidPath_ThrowsBeforeReturningSegments()
    {
        UVTTData data = CreateMap(
            new[] { Point(1, 2), Point(3, 4) },
            new[] { Point(5, 6), null });

        Assert.Throws<InvalidDataException>(() => UVTTWallExtractor.Extract(data));
    }

    private static void AssertSegment(
        GridGeometrySegment segment,
        double startX, double startY, double endX, double endY)
    {
        Assert.That(segment.Start.X, Is.EqualTo(startX).Within(1e-12), "Start.X");
        Assert.That(segment.Start.Y, Is.EqualTo(startY).Within(1e-12), "Start.Y");
        Assert.That(segment.End.X, Is.EqualTo(endX).Within(1e-12), "End.X");
        Assert.That(segment.End.Y, Is.EqualTo(endY).Within(1e-12), "End.Y");
    }

    private static UVTTData CreateMap(params UVTTPoint[][] paths)
    {
        return new UVTTData
        {
            Format = 0.3,
            Resolution = new UVTTResolution
            {
                GridType = "square",
                MapSize = Point(30, 18),
                MapOrigin = Point(0, 0),
                PixelsPerGrid = 100
            },
            LineOfSight = paths
        };
    }

    private static UVTTPoint Point(double x, double y)
    {
        return new UVTTPoint { X = x, Y = y };
    }
}
