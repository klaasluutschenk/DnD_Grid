public static class UVTTCoordinateConverter
{
    public static GridGeometryPoint ToGridPoint(
        UVTTPoint point, int mapHeight)
    {
        return new GridGeometryPoint(
            point.X,
            mapHeight - point.Y
        );
    }
}