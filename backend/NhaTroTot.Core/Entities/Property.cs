using System;
using System.Collections.Generic;

namespace NhaTroTot.Core.Entities;

public class Property
{
    public int Id { get; set; }
    public int LandlordId { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string District { get; set; } = "";
    public string City { get; set; } = "Hồ Chí Minh";
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Landlord { get; set; } = null!;
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
