using NUnit.Framework;

public class SegmentIntersectionTests
{
    // Each named fixture is independently checked in all eight endpoint/segment orders.
    // The near-contact fixtures specify the agreed 1e-8 grid-unit tolerance.
    [TestCase(0, 0, 4, 0, 2, -2, 2, 2, true,
        TestName = "HorizontalVerticalCross")]
    [TestCase(2, -2, 2, 2, 0, 0, 4, 0, true,
        TestName = "VerticalHorizontalCross")]
    [TestCase(0, 0, 4, 4, 0, 4, 4, 0, true,
        TestName = "DiagonalCross")]
    [TestCase(-4, -4, -1, -1, -4, -1, -1, -4, true,
        TestName = "NegativeCoordinatesCross")]
    [TestCase(0.5, 1.5, 1.5, 1.5, 1.000278, 1.2, 1.000278, 1.8, true,
        TestName = "FractionalCross")]
    [TestCase(0.5, 0.5, 1.5, 0.5, 0.75, 0.25, 1.25, 0.75, true,
        TestName = "FractionalDiagonalCross")]
    [TestCase(0, 0, 4, 0, 0, 1, 4, 1, false,
        TestName = "ParallelHorizontalSeparate")]
    [TestCase(0, 0, 0, 4, 1, 0, 1, 4, false,
        TestName = "ParallelVerticalSeparate")]
    [TestCase(0, 0, 4, 4, 0, 1, 4, 5, false,
        TestName = "ParallelDiagonalSeparate")]
    [TestCase(0, 0, 1, 0, 2, -1, 2, 1, false,
        TestName = "InfiniteLineCrossOutsideFirstSegment")]
    [TestCase(0, 0, 4, 0, 2, 1, 2, 3, false,
        TestName = "InfiniteLineCrossOutsideSecondSegment")]
    [TestCase(0, 0, 4, 4, 0, 3, 1, 4, false,
        TestName = "BoundingBoxesOverlapButNoIntersection")]
    [TestCase(0, 0, 2, 2, 2, 2, 4, 0, true,
        TestName = "SharedEndpoint")]
    [TestCase(0, 0, 4, 0, 2, 0, 2, 2, true,
        TestName = "TJunctionAtWallEndpoint")]
    [TestCase(0, 0, 2, 0, 2, -2, 2, 2, true,
        TestName = "TJunctionAtMovementEndpoint")]
    [TestCase(0, 0, 4, 0, 2, 0, 6, 0, true,
        TestName = "CollinearHorizontalPartialOverlap")]
    [TestCase(0, 0, 0, 4, 0, 2, 0, 6, true,
        TestName = "CollinearVerticalPartialOverlap")]
    [TestCase(0, 0, 4, 4, 2, 2, 6, 6, true,
        TestName = "CollinearDiagonalPartialOverlap")]
    [TestCase(0, 0, 6, 0, 2, 0, 4, 0, true,
        TestName = "CollinearContained")]
    [TestCase(0, 0, 4, 0, 0, 0, 4, 0, true,
        TestName = "CollinearIdentical")]
    [TestCase(0, 0, 2, 0, 2, 0, 4, 0, true,
        TestName = "CollinearEndpointTouch")]
    [TestCase(0, 0, 2, 0, 3, 0, 5, 0, false,
        TestName = "CollinearHorizontalGap")]
    [TestCase(0, 0, 0, 2, 0, 3, 0, 5, false,
        TestName = "CollinearVerticalGap")]
    [TestCase(0, 0, 2, 2, 3, 3, 5, 5, false,
        TestName = "CollinearDiagonalGap")]
    [TestCase(2, 0, 2, 0, 0, 0, 4, 0, false,
        TestName = "ZeroLengthOnOtherSegment")]
    [TestCase(2, 1, 2, 1, 0, 0, 4, 0, false,
        TestName = "ZeroLengthAwayFromOtherSegment")]
    [TestCase(1, 1, 1, 1, 1, 1, 1, 1, false,
        TestName = "BothZeroLengthAtSamePoint")]
    [TestCase(1, 1, 1, 1, 2, 2, 2, 2, false,
        TestName = "BothZeroLengthAtDifferentPoints")]
    [TestCase(0, 0, 4, 0, 1, 1e-10, 3, 1e-10, true,
        TestName = "NearCollinearWithinTolerance")]
    [TestCase(0, 0, 4, 0, 1, 2e-08, 3, 2e-08, false,
        TestName = "NearCollinearOutsideTolerance")]
    [TestCase(0, 0, 2, 0, 2.0000000001, 0, 4, 0, true,
        TestName = "NearEndpointWithinTolerance")]
    [TestCase(0, 0, 2, 0, 2.00000002, 0, 4, 0, false,
        TestName = "NearEndpointOutsideTolerance")]
    [TestCase(0.5, 0.5, 1.5, 0.5, 0.5, 0.500278, 1.5, 0.500278, false,
        TestName = "RealisticFractionalOffsetDoesNotSnap")]
    [TestCase(0, 0, 4, 0, 2, -1e-07, 2, 1e-07, true,
        TestName = "ShortNonZeroSegmentCrosses")]
    [TestCase(0, 0, 10000, 0, 1, 2e-08, 3, 2e-08, false,
        TestName = "LongSegmentSmallOffsetDoesNotSnap")]
    public void Intersects_ReturnsExpectedResultInEveryOrder(
        double ax, double ay, double bx, double by,
        double cx, double cy, double dx, double dy,
        bool expected)
    {
        GridGeometryPoint a = new GridGeometryPoint(ax, ay);
        GridGeometryPoint b = new GridGeometryPoint(bx, by);
        GridGeometryPoint c = new GridGeometryPoint(cx, cy);
        GridGeometryPoint d = new GridGeometryPoint(dx, dy);

        AssertIntersection(a, b, c, d, expected, "AB vs CD");
        AssertIntersection(b, a, c, d, expected, "BA vs CD");
        AssertIntersection(a, b, d, c, expected, "AB vs DC");
        AssertIntersection(b, a, d, c, expected, "BA vs DC");

        AssertIntersection(c, d, a, b, expected, "CD vs AB");
        AssertIntersection(d, c, a, b, expected, "DC vs AB");
        AssertIntersection(c, d, b, a, expected, "CD vs BA");
        AssertIntersection(d, c, b, a, expected, "DC vs BA");
    }

    private static void AssertIntersection(
        GridGeometryPoint a, GridGeometryPoint b,
        GridGeometryPoint c, GridGeometryPoint d,
        bool expected, string order)
    {
        Assert.That(
            SegmentIntersection.Intersects(a, b, c, d),
            Is.EqualTo(expected),
            $"Unexpected intersection result for {order}.");
    }
}
