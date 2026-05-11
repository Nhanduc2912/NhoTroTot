using System.Collections.Generic;

namespace NhaTroTot.Core.DTOs.Report;

public record RevenueByMonthDto(
    int Month,
    int Year,
    decimal Revenue
);

public record RevenueReportDto(
    int Year,
    decimal TotalRevenue,
    List<RevenueByMonthDto> MonthlyRevenues
);

public record OccupancyReportDto(
    int TotalRooms,
    int OccupiedRooms,
    int AvailableRooms,
    int MaintenanceRooms,
    double OccupancyRate
);

public record DebtReportDto(
    int RoomId,
    string RoomNumber,
    string PropertyName,
    string TenantName,
    decimal DebtAmount,
    int InvoiceId,
    int Month,
    int Year
);

public record DashboardOverviewDto(
    int TotalProperties,
    int TotalRooms,
    int TotalTenants,
    decimal MonthlyExpectedRevenue,
    decimal MonthlyActualRevenue
);
