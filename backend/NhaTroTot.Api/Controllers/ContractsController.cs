using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Contract;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var userId = GetUserId();

        if (role == "Landlord")
        {
            var result = await _contractService.GetByLandlordAsync(userId);
            return Ok(result.Value);
        }
        else if (role == "Tenant")
        {
            var result = await _contractService.GetByTenantAsync(userId);
            return Ok(result.Value);
        }

        return Forbid();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _contractService.GetByIdAsync(id, GetUserId(), User.FindFirst(ClaimTypes.Role)!.Value);
        if (!result.IsSuccess) return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Create([FromBody] CreateContractDto dto)
    {
        var result = await _contractService.CreateAsync(dto, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPatch("{id}/terminate")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Terminate(int id)
    {
        var result = await _contractService.TerminateAsync(id, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return NoContent();
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
