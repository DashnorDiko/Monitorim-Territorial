using NetTopologySuite.Geometries;

namespace Monitorim.Api.Entities;

public class AnomaliIlegale
{
    public int Id { get; set; }
    public int BashkiId { get; set; }
    public string Titull { get; set; } = string.Empty;
    public string? Pershkrim { get; set; }
    public string Status { get; set; } = "E_RE";
    public byte ShkallaRrezikut { get; set; }
    public Geometry Geometry6870 { get; set; } = default!;
    public string? ImageryUrl { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Bashki? Bashki { get; set; }
}
