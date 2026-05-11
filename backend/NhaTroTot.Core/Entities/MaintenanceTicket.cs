using NhaTroTot.Core.Enums;
using System;

namespace NhaTroTot.Core.Entities;

public class MaintenanceTicket
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int ReportedById { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public Room Room { get; set; } = null!;
}
