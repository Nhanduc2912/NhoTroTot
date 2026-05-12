using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Ticket;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
    {
        var result = await _ticketService.CreateAsync(dto, GetUserId());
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
            var result = await _ticketService.GetByLandlordAsync(userId);
            return Ok(result.Value);
        }
        else
        {
            var result = await _ticketService.GetByTenantAsync(userId);
            return Ok(result.Value);
        }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
    {
        var result = await _ticketService.UpdateStatusAsync(id, dto.Status, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return NoContent();
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
