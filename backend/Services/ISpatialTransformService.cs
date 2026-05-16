using NetTopologySuite.Geometries;

namespace Monitorim.Api.Services;

public interface ISpatialTransformService
{
    Geometry ToWgs84(Geometry sourceGeometry);
}
