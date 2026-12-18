using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class UVTTData
{
    [JsonProperty("format")]
    public double Format;

    [JsonProperty("resolution")]
    public UVTTResolution Resolution;

    [JsonProperty("line_of_sight")]
    public UVTTPoint[][] LineOfSight;

    [JsonProperty("objects_line_of_sight")]
    public JToken ObjectsLineOfSight;

    [JsonProperty("portals")]
    public UVTTPortal[] Portals;

    [JsonProperty("image")]
    public string Image;
}

public class UVTTResolution
{
    [JsonProperty("map_origin")]
    public UVTTPoint MapOrigin;

    [JsonProperty("map_size")]
    public UVTTPoint MapSize;

    [JsonProperty("pixels_per_grid")]
    public int PixelsPerGrid;

    [JsonProperty("grid_type")]
    public string GridType;
}

public class UVTTPoint
{
    [JsonProperty("x")]
    public double X;

    [JsonProperty("y")]
    public double Y;
}

public class UVTTPortal
{
    [JsonProperty("position")]
    public UVTTPoint Position;

    [JsonProperty("bounds")]
    public UVTTPoint[] Bounds;

    [JsonProperty("rotation")]
    public double Rotation;

    [JsonProperty("freestanding")]
    public bool Freestanding;

    [JsonProperty("closed")]
    public bool Closed;
}