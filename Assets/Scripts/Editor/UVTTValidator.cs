using System;
using System.IO;

public static class UVTTValidator
{
    public static void Validate(UVTTData data)
    {
        if (data == null)
        {
            throw new InvalidDataException(
                "The UVTT file contains no map data.");
        }

        if (data.Format != 0.3)
        {
            throw new InvalidDataException(
                $"Unsupported UVTT format: {data.Format}");
        }

        UVTTResolution resolution = data.Resolution;

        if (resolution == null)
        {
            throw new InvalidDataException(
                "The UVTT resolution is missing.");
        }

        if (resolution.GridType != "square")
        {
            throw new InvalidDataException(
                "Only square grids are supported.");
        }

        if (resolution.MapSize == null ||
            !IsValidDimension(resolution.MapSize.X) ||
            !IsValidDimension(resolution.MapSize.Y))
        {
            throw new InvalidDataException(
                "The UVTT map dimensions are invalid.");
        }

        if (resolution.MapOrigin == null ||
            resolution.MapOrigin.X != 0 ||
            resolution.MapOrigin.Y != 0)
        {
            throw new InvalidDataException(
                "Non-zero or missing map origins are not supported.");
        }

        if (resolution.PixelsPerGrid <= 0)
        {
            throw new InvalidDataException(
                "Pixels per grid must be positive.");
        }
    }

    private static bool IsValidDimension(double value)
    {
        return value > 0
            && value <= int.MaxValue
            && value == Math.Floor(value);
    }
}