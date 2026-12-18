public readonly struct GridGeometrySegment
{
    public GridGeometryPoint Start { get; }
    public GridGeometryPoint End { get; }

    public GridGeometrySegment(
        GridGeometryPoint start,
        GridGeometryPoint end)
    {
        Start = start;
        End = end;
    }
}