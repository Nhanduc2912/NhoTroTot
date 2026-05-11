using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Report;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IReportService
{
    Task<Result<RevenueReportDto>> GetRevenueReportAsync(int landlordId, int year, int? propertyId = null);
    Task<Result<OccupancyReportDto>> GetOccupancyReportAsync(int landlordId, int? propertyId = null);
    Task<Result<List<DebtReportDto>>> GetDebtReportAsync(int landlordId);
    Task<Result<DashboardOverviewDto>> GetDashboardOverviewAsync(int landlordId);
}
