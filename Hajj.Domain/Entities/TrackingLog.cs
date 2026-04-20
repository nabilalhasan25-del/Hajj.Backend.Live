using Hajj.Domain.Enums;

namespace Hajj.Domain.Entities;

public class TrackingLog
{
    public Guid Id { get; set; }
    public Guid PilgrimId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int BatteryLevel { get; set; }
    public PilgrimStatus StatusAtTime { get; set; }
    public string? AreaName { get; set; } // e.g. Mina, Arafat
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Pilgrim? Pilgrim { get; set; }
}
