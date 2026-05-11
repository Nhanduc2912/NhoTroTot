using System;

namespace NhaTroTot.Core.Entities;

public class RoommateProfile
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public decimal Budget { get; set; }
    public string? PreferredDistrict { get; set; }
    public DateTime? MoveInDate { get; set; }
    public int SleepTime { get; set; }
    public int CleanlinessScore { get; set; }
    public int NoiseTolerance { get; set; }
    public bool HasPet { get; set; }
    public bool SmokingAllowed { get; set; }
    public string GenderPreference { get; set; } = "any";
    public string? Bio { get; set; }
    public bool IsActive { get; set; } = true;

    public User Tenant { get; set; } = null!;
}
