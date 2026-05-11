using System;

namespace NhaTroTot.Core.Entities;

public class MeterReading
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public DateTime ReadingDate { get; set; }
    public decimal ElectricOld { get; set; }
    public decimal ElectricNew { get; set; }
    public decimal WaterOld { get; set; }
    public decimal WaterNew { get; set; }
    public string? OcrImageUrl { get; set; }
    public float OcrConfidence { get; set; }
    public int CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Room Room { get; set; } = null!;
}
