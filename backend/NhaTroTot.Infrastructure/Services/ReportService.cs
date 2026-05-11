using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Report;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<RevenueReportDto>> GetRevenueReportAsync(int landlordId, int year, int? propertyId = null)
    {
        var query = _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Room).ThenInclude(r => r.Property)
            .Where(i => i.Contract.Room.Property.LandlordId == landlordId && i.Year == year);

        if (propertyId.HasValue)
        {
            query = query.Where(i => i.Contract.Room.PropertyId == propertyId.Value);
        }

        var invoices = await query.ToListAsync();

        var monthlyRevenues = invoices
            .GroupBy(i => i.Month)
            .Select(g => new RevenueByMonthDto(
                g.Key,
                year,
                g.Sum(i => i.PaidAmount) // Doanh thu thực tế là tiền đã thu
            ))
            .OrderBy(r => r.Month)
            .ToList();

        // Fill missing months with 0
        var fullMonthlyRevenues = new List<RevenueByMonthDto>();
        for (int m = 1; m <= 12; m++)
        {
            var existing = monthlyRevenues.FirstOrDefault(x => x.Month == m);
            fullMonthlyRevenues.Add(existing ?? new RevenueByMonthDto(m, year, 0));
        }

        var totalRevenue = fullMonthlyRevenues.Sum(x => x.Revenue);

        return Result<RevenueReportDto>.Success(new RevenueReportDto(year, totalRevenue, fullMonthlyRevenues));
    }

    public async Task<Result<OccupancyReportDto>> GetOccupancyReportAsync(int landlordId, int? propertyId = null)
    {
        var query = _db.Rooms
            .Include(r => r.Property)
            .Where(r => r.Property.LandlordId == landlordId);

        if (propertyId.HasValue)
        {
            query = query.Where(r => r.PropertyId == propertyId.Value);
        }

        var rooms = await query.ToListAsync();
        
        int total = rooms.Count;
        if (total == 0) return Result<OccupancyReportDto>.Success(new OccupancyReportDto(0, 0, 0, 0, 0));

        int occupied = rooms.Count(r => r.Status == RoomStatus.Occupied);
        int available = rooms.Count(r => r.Status == RoomStatus.Available);
        int maintenance = rooms.Count(r => r.Status == RoomStatus.Maintenance);
        double rate = (double)occupied / total;

        return Result<OccupancyReportDto>.Success(new OccupancyReportDto(total, occupied, available, maintenance, rate));
    }

    public async Task<Result<List<DebtReportDto>>> GetDebtReportAsync(int landlordId)
    {
        var debts = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Room).ThenInclude(r => r.Property)
            .Include(i => i.Contract).ThenInclude(c => c.Tenant)
            .Where(i => i.Contract.Room.Property.LandlordId == landlordId && 
                        (i.Status == InvoiceStatus.Unpaid || i.Status == InvoiceStatus.PartialPaid || i.Status == InvoiceStatus.Overdue))
            .OrderBy(i => i.DueDate)
            .ToListAsync();

        var result = debts.Select(i => new DebtReportDto(
            i.RoomId,
            i.Contract.Room.RoomNumber,
            i.Contract.Room.Property.Name,
            i.Contract.Tenant.FullName,
            i.TotalAmount - i.PaidAmount,
            i.Id,
            i.Month,
            i.Year
        )).ToList();

        return Result<List<DebtReportDto>>.Success(result);
    }

    public async Task<Result<DashboardOverviewDto>> GetDashboardOverviewAsync(int landlordId)
    {
        var totalProperties = await _db.Properties.CountAsync(p => p.LandlordId == landlordId);
        
        var rooms = await _db.Rooms.Where(r => r.Property.LandlordId == landlordId).ToListAsync();
        var totalRooms = rooms.Count;

        var activeContracts = await _db.Contracts
            .Include(c => c.Room).ThenInclude(r => r.Property)
            .Where(c => c.Room.Property.LandlordId == landlordId && c.Status == ContractStatus.Active)
            .ToListAsync();
            
        var totalTenants = activeContracts.Select(c => c.TenantId).Distinct().Count();

        var now = DateTime.UtcNow;
        var currentMonthInvoices = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Room).ThenInclude(r => r.Property)
            .Where(i => i.Contract.Room.Property.LandlordId == landlordId && i.Month == now.Month && i.Year == now.Year)
            .ToListAsync();

        var expectedRevenue = currentMonthInvoices.Sum(i => i.TotalAmount);
        var actualRevenue = currentMonthInvoices.Sum(i => i.PaidAmount);

        return Result<DashboardOverviewDto>.Success(new DashboardOverviewDto(
            totalProperties,
            totalRooms,
            totalTenants,
            expectedRevenue,
            actualRevenue
        ));
    }
}
