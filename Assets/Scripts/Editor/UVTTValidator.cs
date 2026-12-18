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

        ValidateWallPaths(data);
    }

    private static bool IsValidDimension(double value)
    {
        return value > 0
            && value <= int.MaxValue
            && value == Math.Floor(value);
    }

    private static void ValidateWallPaths(UVTTData data)
    {
        if (data.LineOfSight == null)
        {
            throw new InvalidDataException(
                "The UVTT wall paths are missing.");
        }

        for (int i = 0; i < data.LineOfSight.Length; i++)
        {
            UVTTPoint[] path = data.LineOfSight[i];

            if (path == null || path.Length < 2)
            {
                throw new InvalidDataException(
                    $"Wall path {i} contains fewer than two points.");
            }

            for (int j = 0; j < path.Length; j++)
            {
                UVTTPoint point = path[j];

                if (point == null ||
                    double.IsNaN(point.X) ||
                    double.IsInfinity(point.X) ||
                    double.IsNaN(point.Y) ||
                    double.IsInfinity(point.Y))
                {
                    throw new InvalidDataException(
                        $"Wall path {i} contains an invalid point at index {j}.");
                }
            }
        }
    }
}