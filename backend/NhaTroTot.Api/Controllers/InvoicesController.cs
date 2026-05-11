using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost("generate")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Generate([FromBody] GenerateInvoiceRequest request)
    {
        var result = await _invoiceService.GenerateFromMeterAsync(request.MeterId, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var userId = GetUserId();

        if (role == "Landlord")
        {
            var result = await _invoiceService.GetByLandlordAsync(userId);
            return Ok(result.Value);
        }
        else if (role == "Tenant")
        {
            var result = await _invoiceService.GetByTenantAsync(userId);
            return Ok(result.Value);
        }

        return Forbid();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _invoiceService.GetByIdAsync(id, GetUserId(), User.FindFirst(ClaimTypes.Role)!.Value);
        if (!result.IsSuccess) return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}

public class GenerateInvoiceRequest
{
    public int MeterId { get; set; }
}
