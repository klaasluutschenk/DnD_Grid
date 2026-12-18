using System;
using System.IO;
using NUnit.Framework;

public class UVTTImageExtractorTests
{
    // A real 300 x 100 RGBA PNG with a partially transparent pixel color.
    private const string ValidPngBase64 =
        "iVBORw0KGgoAAAANSUhEUgAAASwAAABkCAYAAAA8AQ3AAAABaUlEQVR4nO3UMQ3AIAAAwdIZFajAHdZr" +
        "oRv55E7BTz/m2ucBCHhvBwD8ZVhAhmEBGYYFZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhA" +
        "hmEBGYYFZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhAhmEBGYYFZBgWkGFYQIZhARmGBWQY" +
        "FpBhWECGYQEZhgVkGBaQYVhAhmEBGYYFZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhAhmEB" +
        "GYYFZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhAhmEBGYYFZBgWkGFYQIZhARmGBWQYFpBh" +
        "WECGYQEZhgVkGBaQYVhAhmEBGYYFZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhAhmEBGYYF" +
        "ZBgWkGFYQIZhARmGBWQYFpBhWECGYQEZhgVkGBaQYVhAhmEBGR/g2AGtqPhtxAAAAABJRU5ErkJggg==";

    [Test]
    public void Extract_ValidPng_ReturnsOriginalBytesUnchanged()
    {
        UVTTData data = CreateMap();
        byte[] expected = Convert.FromBase64String(ValidPngBase64);

        Assert.That(UVTTImageExtractor.Extract(data), Is.EqualTo(expected));
    }

    [Test]
    public void Extract_Base64WithWhitespace_ReturnsOriginalBytes()
    {
        UVTTData data = CreateMap();
        data.Image = " " + ValidPngBase64 + "\n";

        Assert.That(
            UVTTImageExtractor.Extract(data),
            Is.EqualTo(Convert.FromBase64String(ValidPngBase64)));
    }

    [Test]
    public void Extract_NullData_Rejects()
    {
        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(null));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Extract_MissingImage_Rejects(string image)
    {
        UVTTData data = CreateMap();
        data.Image = image;

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    [Test]
    public void Extract_InvalidBase64_Rejects()
    {
        UVTTData data = CreateMap();
        data.Image = "not-valid-Base64!";

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    [TestCase(1)]
    [TestCase(8)]
    [TestCase(24)]
    [TestCase(32)]
    public void Extract_TruncatedHeader_Rejects(int length)
    {
        UVTTData data = CreateMap();
        byte[] bytes = Convert.FromBase64String(ValidPngBase64);
        Array.Resize(ref bytes, length);
        data.Image = Convert.ToBase64String(bytes);

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    [TestCase(0, 0)]
    [TestCase(7, 0)]
    [TestCase(11, 12)]
    [TestCase(12, 88)]
    [TestCase(15, 88)]
    public void Extract_InvalidSignatureOrHeader_Rejects(int offset, int replacement)
    {
        UVTTData data = CreateMap();
        byte[] bytes = Convert.FromBase64String(ValidPngBase64);
        bytes[offset] = (byte)replacement;
        data.Image = Convert.ToBase64String(bytes);

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    [TestCase(4, 1, 100)]
    [TestCase(3, 2, 100)]
    [TestCase(3, 1, 200)]
    public void Extract_DimensionsDoNotMatchMetadata_Rejects(
        int width, int height, int pixelsPerGrid)
    {
        UVTTData data = CreateMap();
        data.Resolution.MapSize = new UVTTPoint { X = width, Y = height };
        data.Resolution.PixelsPerGrid = pixelsPerGrid;

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    [Test]
    public void Extract_InvalidMapMetadata_RejectsBeforeImageExtraction()
    {
        UVTTData data = CreateMap();
        data.Resolution.PixelsPerGrid = 0;

        Assert.Throws<InvalidDataException>(() => UVTTImageExtractor.Extract(data));
    }

    private static UVTTData CreateMap()
    {
        return new UVTTData
        {
            Format = 0.3,
            Resolution = new UVTTResolution
            {
                GridType = "square",
                MapSize = new UVTTPoint { X = 3, Y = 1 },
                MapOrigin = new UVTTPoint { X = 0, Y = 0 },
                PixelsPerGrid = 100
            },
            LineOfSight = Array.Empty<UVTTPoint[]>(),
            Image = ValidPngBase64
        };
    }
}
