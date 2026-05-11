using NhaTroTot.Core.Enums;
using System;
using System.Collections.Generic;

namespace NhaTroTot.Core.Entities;

public class Room
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    public double Area { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal ElectricPrice { get; set; }
    public decimal WaterPrice { get; set; }
    public decimal WifiPrice { get; set; }
    public decimal GarbagePrice { get; set; }
    public int MaxOccupancy { get; set; } = 2;
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public string? ImagesJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Property Property { get; set; } = null!;
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();
}
