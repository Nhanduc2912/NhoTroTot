using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Roommate;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoommatesController : ControllerBase
{
    private readonly IRoommateService _roommateService;

    public RoommatesController(IRoommateService roommateService)
    {
        _roommateService = roommateService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] string? district, [FromQuery] decimal? maxBudget)
    {
        var result = await _roommateService.GetAllActiveAsync(district, maxBudget);
        return Ok(result.Value);
    }

    [HttpGet("profile")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> GetMyProfile()
    {
        var result = await _roommateService.GetMyProfileAsync(GetUserId());
        if (!result.IsSuccess) return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("profile")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> SaveProfile([FromBody] SaveProfileDto dto)
    {
        var result = await _roommateService.SaveProfileAsync(GetUserId(), dto);
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpGet("matches")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> GetMatches()
    {
        var result = await _roommateService.GetMatchesAsync(GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
