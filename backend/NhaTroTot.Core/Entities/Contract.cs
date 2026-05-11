using NhaTroTot.Core.Enums;
using System;
using System.Collections.Generic;

namespace NhaTroTot.Core.Entities;

public class Contract
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int TenantId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal DepositAmount { get; set; }
    public ContractStatus Status { get; set; } = ContractStatus.Active;
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;

    public Room Room { get; set; } = null!;
    public User Tenant { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
