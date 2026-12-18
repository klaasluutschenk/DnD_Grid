using System;
using System.IO;

public static class UVTTImageExtractor
{
    private static readonly byte[] PngSignature =
    {
        137, 80, 78, 71, 13, 10, 26, 10
    };

    public static byte[] Extract(UVTTData data)
    {
        UVTTValidator.Validate(data);

        if (string.IsNullOrWhiteSpace(data.Image))
        {
            throw new InvalidDataException(
                "The UVTT file contains no background image.");
        }

        byte[] imageBytes;

        try
        {
            imageBytes = Convert.FromBase64String(data.Image);
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException(
                "The UVTT background image is not valid Base64.",
                exception);
        }

        ValidatePng(imageBytes, data.Resolution);

        return imageBytes;
    }

    private static void ValidatePng(
        byte[] imageBytes,
        UVTTResolution resolution)
    {
        if (imageBytes.Length < 33)
        {
            throw new InvalidDataException(
                "The PNG header is incomplete.");
        }

        for (int i = 0; i < PngSignature.Length; i++)
        {
            if (imageBytes[i] != PngSignature[i])
            {
                throw new InvalidDataException(
                    "The background image is not a PNG.");
            }
        }

        if (ReadUInt32(imageBytes, 8) != 13 ||
            imageBytes[12] != 'I' ||
            imageBytes[13] != 'H' ||
            imageBytes[14] != 'D' ||
            imageBytes[15] != 'R')
        {
            throw new InvalidDataException(
                "The PNG image header is invalid.");
        }

        uint width = ReadUInt32(imageBytes, 16);
        uint height = ReadUInt32(imageBytes, 20);

        long expectedWidth =
            (long)resolution.MapSize.X * resolution.PixelsPerGrid;

        long expectedHeight =
            (long)resolution.MapSize.Y * resolution.PixelsPerGrid;

        if (width != expectedWidth || height != expectedHeight)
        {
            throw new InvalidDataException(
                $"PNG dimensions are {width} x {height}, " +
                $"but expected {expectedWidth} x {expectedHeight}.");
        }
    }

    private static uint ReadUInt32(byte[] bytes, int offset)
    {
        return
            ((uint)bytes[offset] << 24) |
            ((uint)bytes[offset + 1] << 16) |
            ((uint)bytes[offset + 2] << 8) |
            bytes[offset + 3];
    }
}