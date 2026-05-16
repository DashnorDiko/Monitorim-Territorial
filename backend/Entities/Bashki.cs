using NetTopologySuite.Geometries;

namespace Monitorim.Api.Entities;

public class Bashki
{
    public int Id { get; set; }
    public string Emri { get; set; } = string.Empty;
    public string? Kodi { get; set; }
    public Geometry Kufiri { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public ICollection<AnomaliIlegale> Anomali { get; set; } = new List<AnomaliIlegale>();
}
