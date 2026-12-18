using System;
using System.IO;
using NUnit.Framework;

public class UVTTValidatorTests
{
    [Test]
    public void Validate_ValidMap_Accepts()
    {
        Assert.DoesNotThrow(() => UVTTValidator.Validate(CreateMap()));
    }

    [Test]
    public void Validate_EmptyWallCollection_Accepts()
    {
        UVTTData data = CreateMap();
        data.LineOfSight = Array.Empty<UVTTPoint[]>();

        Assert.DoesNotThrow(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_NullData_Rejects()
    {
        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(null));
    }

    [TestCase(0.2)]
    [TestCase(0.4)]
    [TestCase(double.NaN)]
    public void Validate_UnsupportedFormat_Rejects(double format)
    {
        UVTTData data = CreateMap();
        data.Format = format;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_MissingResolution_Rejects()
    {
        UVTTData data = CreateMap();
        data.Resolution = null;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase("hex")]
    [TestCase(null)]
    public void Validate_UnsupportedGridType_Rejects(string gridType)
    {
        UVTTData data = CreateMap();
        data.Resolution.GridType = gridType;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_MissingMapSize_Rejects()
    {
        UVTTData data = CreateMap();
        data.Resolution.MapSize = null;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(0, 18)]
    [TestCase(30, 0)]
    [TestCase(-1, 18)]
    [TestCase(30, -1)]
    [TestCase(30.5, 18)]
    [TestCase(30, 18.5)]
    [TestCase(2147483648.0, 18)]
    [TestCase(30, 2147483648.0)]
    [TestCase(double.NaN, 18)]
    [TestCase(30, double.PositiveInfinity)]
    public void Validate_InvalidMapDimensions_Rejects(double width, double height)
    {
        UVTTData data = CreateMap();
        data.Resolution.MapSize = Point(width, height);

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_MissingMapOrigin_Rejects()
    {
        UVTTData data = CreateMap();
        data.Resolution.MapOrigin = null;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(1, 0)]
    [TestCase(0, -1)]
    public void Validate_NonZeroMapOrigin_Rejects(double x, double y)
    {
        UVTTData data = CreateMap();
        data.Resolution.MapOrigin = Point(x, y);

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Validate_NonPositivePixelsPerGrid_Rejects(int pixels)
    {
        UVTTData data = CreateMap();
        data.Resolution.PixelsPerGrid = pixels;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_MissingWallCollection_Rejects()
    {
        UVTTData data = CreateMap();
        data.LineOfSight = null;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_NullPath_Rejects()
    {
        UVTTData data = CreateMap();
        data.LineOfSight = new UVTTPoint[][] { null };

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(0)]
    [TestCase(1)]
    public void Validate_PathWithFewerThanTwoPoints_Rejects(int pointCount)
    {
        UVTTData data = CreateMap();
        UVTTPoint[] path = new UVTTPoint[pointCount];

        for (int i = 0; i < pointCount; i++)
        {
            path[i] = Point(1, 2);
        }

        data.LineOfSight = new[] { path };
        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(0)]
    [TestCase(1)]
    public void Validate_NullPoint_Rejects(int index)
    {
        UVTTData data = CreateMap();
        data.LineOfSight[0][index] = null;

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [TestCase(double.NaN, 1)]
    [TestCase(1, double.NaN)]
    [TestCase(double.PositiveInfinity, 1)]
    [TestCase(1, double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity, 1)]
    [TestCase(1, double.NegativeInfinity)]
    public void Validate_NonFinitePoint_Rejects(double x, double y)
    {
        UVTTData data = CreateMap();
        data.LineOfSight[0][1] = Point(x, y);

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_DuplicateConsecutivePoints_Accepts()
    {
        UVTTData data = CreateMap();
        data.LineOfSight = new[]
        {
            new[] { Point(1, 2), Point(1, 2), Point(3, 4) }
        };

        Assert.DoesNotThrow(() => UVTTValidator.Validate(data));
    }

    [Test]
    public void Validate_InvalidLaterPath_RejectsWholeMap()
    {
        UVTTData data = CreateMap();
        data.LineOfSight = new[]
        {
            new[] { Point(1, 2), Point(3, 4) },
            new[] { Point(5, 6), Point(double.NaN, 7) }
        };

        Assert.Throws<InvalidDataException>(() => UVTTValidator.Validate(data));
    }

    private static UVTTData CreateMap()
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
            LineOfSight = new[]
            {
                new[] { Point(1, 2), Point(3, 4) }
            }
        };
    }

    private static UVTTPoint Point(double x, double y)
    {
        return new UVTTPoint { X = x, Y = y };
    }
}
