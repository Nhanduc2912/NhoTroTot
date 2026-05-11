using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Invoice;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _db;

    public InvoiceService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<InvoiceResponseDto>> GenerateFromMeterAsync(int meterId, int landlordId)
    {
        var meter = await _db.MeterReadings
            .Include(m => m.Room).ThenInclude(r => r.Property)
            .Include(m => m.Room).ThenInclude(r => r.Contracts.Where(c => c.Status == ContractStatus.Active))
            .FirstOrDefaultAsync(m => m.Id == meterId);

        if (meter == null) return Result<InvoiceResponseDto>.Failure("Không tìm thấy chỉ số.");
        if (meter.Room.Property.LandlordId != landlordId) return Result<InvoiceResponseDto>.Failure("Bạn không có quyền thao tác trên phòng này.");

        var contract = meter.Room.Contracts.FirstOrDefault();
        if (contract == null) return Result<InvoiceResponseDto>.Failure("Phòng không có hợp đồng active.");

        var room = meter.Room;
        var now = DateTime.UtcNow;

        // Logic from GEMINI.md
        decimal electricCost = (meter.ElectricNew - meter.ElectricOld) * room.ElectricPrice;
        decimal waterCost    = (meter.WaterNew    - meter.WaterOld)    * room.WaterPrice;
        decimal subtotal     = room.MonthlyRent + electricCost + waterCost
                             + room.WifiPrice + room.GarbagePrice;

        // Round up to 1000 VND
        decimal total = Math.Ceiling(subtotal / 1000) * 1000;

        bool exists = await _db.Invoices.AnyAsync(i =>
            i.ContractId == contract.Id &&
            i.Month == now.Month &&
            i.Year == now.Year);

        if (exists) return Result<InvoiceResponseDto>.Failure("Hóa đơn tháng này đã tồn tại.");

        var tenant = await _db.Users.FirstOrDefaultAsync(u => u.Id == contract.TenantId);

        var invoice = new Invoice
        {
            ContractId     = contract.Id,
            RoomId         = room.Id,
            Month          = now.Month,
            Year           = now.Year,
            RentAmount     = room.MonthlyRent,
            ElectricAmount = electricCost,
            WaterAmount    = waterCost,
            WifiAmount     = room.WifiPrice,
            GarbageAmount  = room.GarbagePrice,
            OtherAmount    = 0,
            TotalAmount    = total,
            DueDate        = new DateTime(now.Year, now.Month, 10).AddMonths(1).ToUniversalTime(),
            Status         = InvoiceStatus.Unpaid,
            CreatedAt      = DateTime.UtcNow
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        invoice.Contract = contract;
        invoice.Contract.Tenant = tenant!;
        invoice.Contract.Room = room;

        return Result<InvoiceResponseDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<List<InvoiceResponseDto>>> GetByLandlordAsync(int landlordId)
    {
        var invoices = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Tenant)
            .Include(i => i.Contract).ThenInclude(c => c.Room).ThenInclude(r => r.Property)
            .Where(i => i.Contract.Room.Property.LandlordId == landlordId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Result<List<InvoiceResponseDto>>.Success(invoices.Select(MapToDto).ToList());
    }

    public async Task<Result<List<InvoiceResponseDto>>> GetByTenantAsync(int tenantId)
    {
        var invoices = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Tenant)
            .Include(i => i.Contract).ThenInclude(c => c.Room)
            .Where(i => i.Contract.TenantId == tenantId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Result<List<InvoiceResponseDto>>.Success(invoices.Select(MapToDto).ToList());
    }

    public async Task<Result<InvoiceResponseDto>> GetByIdAsync(int id, int userId, string role)
    {
        var invoice = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Tenant)
            .Include(i => i.Contract).ThenInclude(c => c.Room).ThenInclude(r => r.Property)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null) return Result<InvoiceResponseDto>.Failure("Không tìm thấy hóa đơn.");

        if (role == "Landlord" && invoice.Contract.Room.Property.LandlordId != userId)
        {
            return Result<InvoiceResponseDto>.Failure("Không có quyền truy cập.");
        }
        if (role == "Tenant" && invoice.Contract.TenantId != userId)
        {
            return Result<InvoiceResponseDto>.Failure("Không có quyền truy cập.");
        }

        return Result<InvoiceResponseDto>.Success(MapToDto(invoice));
    }

    private static InvoiceResponseDto MapToDto(Invoice i)
    {
        return new InvoiceResponseDto(
            i.Id,
            i.ContractId,
            i.RoomId,
            i.Contract?.Room?.RoomNumber ?? "",
            i.Contract?.Tenant?.FullName ?? "",
            i.Month,
            i.Year,
            i.RentAmount,
            i.ElectricAmount,
            i.WaterAmount,
            i.WifiAmount,
            i.GarbageAmount,
            i.OtherAmount,
            i.TotalAmount,
            i.PaidAmount,
            i.Status.ToString(),
            i.DueDate,
            i.PaidAt,
            i.CreatedAt
        );
    }
}
