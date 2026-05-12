using Microsoft.AspNetCore.Identity;
using NhaTroTot.Core.Enums;
using System.Collections.Generic;

namespace NhaTroTot.Core.Entities;

public class User : IdentityUser<int>
{
    public string FullName { get; set; } = "";
    public string? CCCD { get; set; }
    public UserRole Role { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public RoommateProfile? RoommateProfile { get; set; }
}
