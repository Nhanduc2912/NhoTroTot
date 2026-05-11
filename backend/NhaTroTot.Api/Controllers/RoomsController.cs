using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Room;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    // GET api/rooms — Public
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] RoomFilterDto filter)
    {
        var result = await _roomService.GetAllAsync(filter);
        return Ok(result.Value);
    }

    // GET api/rooms/landlord — Landlord only
    [HttpGet("landlord")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> GetAllByLandlord([FromQuery] RoomFilterDto filter)
    {
        var result = await _roomService.GetAllByLandlordAsync(GetUserId(), filter);
        return Ok(result.Value);
    }

    // GET api/rooms/5
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _roomService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }

    // POST api/rooms — Landlord only
    [HttpPost]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
    {
        var result = await _roomService.CreateAsync(dto, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    // PUT api/rooms/5 — Landlord only
    [HttpPut("{id}")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto dto)
    {
        var result = await _roomService.UpdateAsync(id, dto, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    // PATCH api/rooms/5/status — Landlord only
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRoomStatusDto dto)
    {
        var result = await _roomService.UpdateStatusAsync(id, dto.Status, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return NoContent();
    }

    // DELETE api/rooms/5 — Landlord only
    [HttpDelete("{id}")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _roomService.DeleteAsync(id, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return NoContent();
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
