using NhaTroTot.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Ticket;

public record CreateTicketDto(
    [Required] int RoomId,
    [Required] string Title,
    string? Description,
    [Required] TicketPriority Priority
);

public record UpdateTicketStatusDto(
    [Required] TicketStatus Status
);

public record TicketResponseDto(
    int Id,
    int RoomId,
    string RoomNumber,
    string PropertyName,
    int ReportedById,
    string ReporterName,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime? ResolvedAt
);
