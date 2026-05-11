using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Meter;
using NhaTroTot.Core.Interfaces;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Landlord")]
public class MetersController : ControllerBase
{
    private readonly IMeterService _meterService;
    private readonly IAiProxyService _aiProxyService;

    public MetersController(IMeterService meterService, IAiProxyService aiProxyService)
    {
        _meterService = meterService;
        _aiProxyService = aiProxyService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMeterDto dto)
    {
        var result = await _meterService.CreateAsync(dto, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpGet("room/{roomId}")]
    public async Task<IActionResult> GetByRoom(int roomId)
    {
        var result = await _meterService.GetByRoomAsync(roomId, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("ocr")]
    public async Task<IActionResult> OcrUpload(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest(new { message = "Không có file ảnh." });
        
        using var stream = file.OpenReadStream();
        var result = await _aiProxyService.ReadMeterAsync(stream, file.FileName);
        
        return Ok(result);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
