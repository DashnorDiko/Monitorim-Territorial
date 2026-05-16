namespace Monitorim.Api.Models;

public class GeoJsonFeatureCollection
{
    public string Type { get; set; } = "FeatureCollection";
    public List<GeoJsonFeature> Features { get; set; } = [];
}

public class GeoJsonFeature
{
    public string Type { get; set; } = "Feature";
    public object? Geometry { get; set; }
    public object Properties { get; set; } = default!;
}
