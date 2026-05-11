using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Landlord")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] int year, [FromQuery] int? propertyId)
    {
        if (year == 0) year = System.DateTime.UtcNow.Year;
        var result = await _reportService.GetRevenueReportAsync(GetUserId(), year, propertyId);
        return Ok(result.Value);
    }

    [HttpGet("occupancy")]
    public async Task<IActionResult> GetOccupancy([FromQuery] int? propertyId)
    {
        var result = await _reportService.GetOccupancyReportAsync(GetUserId(), propertyId);
        return Ok(result.Value);
    }

    [HttpGet("debt")]
    public async Task<IActionResult> GetDebt()
    {
        var result = await _reportService.GetDebtReportAsync(GetUserId());
        return Ok(result.Value);
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview()
    {
        var result = await _reportService.GetDashboardOverviewAsync(GetUserId());
        return Ok(result.Value);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
