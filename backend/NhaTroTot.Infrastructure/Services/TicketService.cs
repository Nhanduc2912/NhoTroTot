using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Ticket;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<TicketResponseDto>> CreateAsync(CreateTicketDto dto, int userId)
    {
        var room = await _db.Rooms.FindAsync(dto.RoomId);
        if (room == null) return Result<TicketResponseDto>.Failure("Không tìm thấy phòng.");

        var ticket = new MaintenanceTicket
        {
            RoomId = dto.RoomId,
            ReportedById = userId,
            Title = dto.Title,
            Description = dto.Description,
            Status = TicketStatus.Open,
            Priority = dto.Priority,
            CreatedAt = DateTime.UtcNow
        };

        _db.MaintenanceTickets.Add(ticket);
        await _db.SaveChangesAsync();

        return Result<TicketResponseDto>.Success(await MapToDtoAsync(ticket));
    }

    public async Task<Result<List<TicketResponseDto>>> GetByLandlordAsync(int landlordId)
    {
        var tickets = await _db.MaintenanceTickets
            .Include(t => t.Room).ThenInclude(r => r.Property)
            .Where(t => t.Room.Property.LandlordId == landlordId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var result = new List<TicketResponseDto>();
        foreach (var t in tickets) result.Add(await MapToDtoAsync(t));
        return Result<List<TicketResponseDto>>.Success(result);
    }

    public async Task<Result<List<TicketResponseDto>>> GetByTenantAsync(int tenantId)
    {
        var tickets = await _db.MaintenanceTickets
            .Include(t => t.Room).ThenInclude(r => r.Property)
            .Where(t => t.ReportedById == tenantId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var result = new List<TicketResponseDto>();
        foreach (var t in tickets) result.Add(await MapToDtoAsync(t));
        return Result<List<TicketResponseDto>>.Success(result);
    }

    public async Task<Result> UpdateStatusAsync(int id, TicketStatus status, int landlordId)
    {
        var ticket = await _db.MaintenanceTickets
            .Include(t => t.Room).ThenInclude(r => r.Property)
            .FirstOrDefaultAsync(t => t.Id == id && t.Room.Property.LandlordId == landlordId);

        if (ticket == null) return Result.Failure("Không tìm thấy ticket hoặc không có quyền.");

        ticket.Status = status;
        if (status == TicketStatus.Resolved || status == TicketStatus.Closed)
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return Result.Success();
    }

    private async Task<TicketResponseDto> MapToDtoAsync(MaintenanceTicket t)
    {
        var user = await _db.Users.FindAsync(t.ReportedById);
        return new TicketResponseDto(
            t.Id,
            t.RoomId,
            t.Room?.RoomNumber ?? "",
            t.Room?.Property?.Name ?? "",
            t.ReportedById,
            user?.FullName ?? "",
            t.Title,
            t.Description,
            t.Status.ToString(),
            t.Priority.ToString(),
            t.CreatedAt,
            t.ResolvedAt
        );
    }
}
