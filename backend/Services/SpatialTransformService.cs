using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using Monitorim.Api.Helpers;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;

namespace Monitorim.Api.Services;

public class SpatialTransformService(IOptions<SpatialOptions> options) : ISpatialTransformService
{
    private readonly SpatialOptions _options = options.Value;

    public Geometry ToWgs84(Geometry sourceGeometry)
    {
        if (sourceGeometry.SRID == _options.TargetSrid)
        {
            return sourceGeometry;
        }

        try
        {
            var transformed = sourceGeometry.Copy();
            var transform = BuildMathTransform();
            transformed.Apply(new MathTransformFilter(transform));
            transformed.SRID = _options.TargetSrid;
            return transformed;
        }
        catch
        {
            // For local demos where CRS definitions are missing, keep geometry usable for map rendering.
            var fallback = sourceGeometry.Copy();
            fallback.SRID = _options.TargetSrid;
            return fallback;
        }
    }

    private MathTransform BuildMathTransform()
    {
        var csFactory = new CoordinateSystemFactory();
        var ctFactory = new CoordinateTransformationFactory();

        // KRGJSH / Albania Grid (EPSG:6870) approximation in WKT, sufficient for demo transformations.
        var sourceWkt =
            "PROJCS[\"D_Albanian_1987_GK_Zone_4\",GEOGCS[\"GCS_Albanian_1987\",DATUM[\"D_Albanian_1987\",SPHEROID[\"Krassowsky_1940\",6378245,298.3]],PRIMEM[\"Greenwich\",0],UNIT[\"Degree\",0.0174532925199433]],PROJECTION[\"Gauss_Kruger\"],PARAMETER[\"False_Easting\",4500000],PARAMETER[\"False_Northing\",0],PARAMETER[\"Central_Meridian\",21],PARAMETER[\"Scale_Factor\",1],PARAMETER[\"Latitude_Of_Origin\",0],UNIT[\"Meter\",1]]";

        var source = csFactory.CreateFromWkt(sourceWkt);
        var target = GeographicCoordinateSystem.WGS84;
        return ctFactory.CreateFromCoordinateSystems(source, target).MathTransform;
    }

    private sealed class MathTransformFilter(MathTransform transform) : ICoordinateSequenceFilter
    {
        public bool Done => false;
        public bool GeometryChanged => true;

        public void Filter(CoordinateSequence seq, int i)
        {
            var ord = transform.Transform([seq.GetX(i), seq.GetY(i)]);
            seq.SetX(i, ord[0]);
            seq.SetY(i, ord[1]);
        }
    }
}
