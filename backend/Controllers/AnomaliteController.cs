using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Monitorim.Api.Data;
using Monitorim.Api.Models;
using Monitorim.Api.Services;
using NetTopologySuite.IO;

namespace Monitorim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnomaliteController(AppDbContext dbContext, ISpatialTransformService spatialTransformService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(GeoJsonFeatureCollection), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? bashkia, [FromQuery] string? status, CancellationToken ct)
    {
        var query = dbContext.AnomaliIlegale
            .Include(a => a.Bashki)
            .AsNoTracking()
            .AsQueryable();

        if (bashkia.HasValue)
        {
            query = query.Where(a => a.BashkiId == bashkia.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.Status == status);
        }

        var anomalies = await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

        var writer = new GeoJsonWriter();
        var response = new GeoJsonFeatureCollection();

        foreach (var anomaly in anomalies)
        {
            var transformedGeometry = spatialTransformService.ToWgs84(anomaly.Geometry6870);
            var rawGeometryJson = writer.Write(transformedGeometry);
            var geometryObject = JsonSerializer.Deserialize<object>(rawGeometryJson);

            response.Features.Add(new GeoJsonFeature
            {
                Geometry = geometryObject,
                Properties = new
                {
                    anomaly.Id,
                    anomaly.Titull,
                    anomaly.Pershkrim,
                    anomaly.Status,
                    anomaly.ShkallaRrezikut,
                    anomaly.ImageryUrl,
                    Bashkia = anomaly.Bashki?.Emri,
                    anomaly.BashkiId,
                    anomaly.CreatedAt
                }
            });
        }

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GeoJsonFeature), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var anomaly = await dbContext.AnomaliIlegale
            .Include(a => a.Bashki)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, ct);

        if (anomaly is null)
        {
            return NotFound(new { message = "Anomalia nuk u gjet." });
        }

        var writer = new GeoJsonWriter();
        var transformedGeometry = spatialTransformService.ToWgs84(anomaly.Geometry6870);
        var geometryObject = JsonSerializer.Deserialize<object>(writer.Write(transformedGeometry));

        return Ok(new GeoJsonFeature
        {
            Geometry = geometryObject,
            Properties = new
            {
                anomaly.Id,
                anomaly.Titull,
                anomaly.Pershkrim,
                anomaly.Status,
                anomaly.ShkallaRrezikut,
                anomaly.ImageryUrl,
                Bashkia = anomaly.Bashki?.Emri,
                anomaly.BashkiId,
                anomaly.CreatedAt
            }
        });
    }
}
