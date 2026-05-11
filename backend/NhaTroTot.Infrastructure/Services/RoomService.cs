using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Room;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class RoomService : IRoomService
{
    private readonly AppDbContext _db;

    public RoomService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<RoomResponseDto>>> GetAllAsync(RoomFilterDto filter)
    {
        var query = _db.Rooms.Include(r => r.Property).AsQueryable();

        if (!string.IsNullOrEmpty(filter.District))
            query = query.Where(r => r.Property.District == filter.District);

        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.MonthlyRent >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.MonthlyRent <= filter.MaxPrice.Value);

        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (System.Enum.TryParse<RoomStatus>(filter.Status, out var status))
                query = query.Where(r => r.Status == status);
        }

        int totalCount = await query.CountAsync();
        
        var rooms = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = rooms.Select(MapToDto).ToList();
        return Result<PagedResult<RoomResponseDto>>.Success(new PagedResult<RoomResponseDto>(dtos, totalCount, filter.Page, filter.PageSize));
    }

    public async Task<Result<PagedResult<RoomResponseDto>>> GetAllByLandlordAsync(int landlordId, RoomFilterDto filter)
    {
        var query = _db.Rooms.Include(r => r.Property)
            .Where(r => r.Property.LandlordId == landlordId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (System.Enum.TryParse<RoomStatus>(filter.Status, out var status))
                query = query.Where(r => r.Status == status);
        }

        int totalCount = await query.CountAsync();
        
        var rooms = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = rooms.Select(MapToDto).ToList();
        return Result<PagedResult<RoomResponseDto>>.Success(new PagedResult<RoomResponseDto>(dtos, totalCount, filter.Page, filter.PageSize));
    }

    public async Task<Result<RoomResponseDto>> GetByIdAsync(int id)
    {
        var room = await _db.Rooms
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (room == null) return Result<RoomResponseDto>.Failure("Không tìm thấy phòng.");

        return Result<RoomResponseDto>.Success(MapToDto(room));
    }

    public async Task<Result<RoomResponseDto>> CreateAsync(CreateRoomDto dto, int landlordId)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == dto.PropertyId && p.LandlordId == landlordId);
        if (property == null) return Result<RoomResponseDto>.Failure("Khu trọ không tồn tại hoặc bạn không có quyền.");

        var room = new Room
        {
            PropertyId = dto.PropertyId,
            RoomNumber = dto.RoomNumber,
            Floor = dto.Floor,
            Area = dto.Area,
            MonthlyRent = dto.MonthlyRent,
            ElectricPrice = dto.ElectricPrice,
            WaterPrice = dto.WaterPrice,
            WifiPrice = dto.WifiPrice,
            GarbagePrice = dto.GarbagePrice,
            MaxOccupancy = dto.MaxOccupancy,
            Status = RoomStatus.Available,
            ImagesJson = dto.Images != null ? JsonSerializer.Serialize(dto.Images) : null
        };

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();

        room.Property = property; // For MapToDto
        return Result<RoomResponseDto>.Success(MapToDto(room));
    }

    public async Task<Result<RoomResponseDto>> UpdateAsync(int id, UpdateRoomDto dto, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property).FirstOrDefaultAsync(r => r.Id == id && r.Property.LandlordId == landlordId);
        if (room == null) return Result<RoomResponseDto>.Failure("Phòng không tồn tại hoặc bạn không có quyền.");

        room.RoomNumber = dto.RoomNumber;
        room.Floor = dto.Floor;
        room.Area = dto.Area;
        room.MonthlyRent = dto.MonthlyRent;
        room.ElectricPrice = dto.ElectricPrice;
        room.WaterPrice = dto.WaterPrice;
        room.WifiPrice = dto.WifiPrice;
        room.GarbagePrice = dto.GarbagePrice;
        room.MaxOccupancy = dto.MaxOccupancy;
        
        if (dto.Images != null)
        {
            room.ImagesJson = JsonSerializer.Serialize(dto.Images);
        }

        await _db.SaveChangesAsync();

        return Result<RoomResponseDto>.Success(MapToDto(room));
    }

    public async Task<Result> UpdateStatusAsync(int id, RoomStatus status, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property).FirstOrDefaultAsync(r => r.Id == id && r.Property.LandlordId == landlordId);
        if (room == null) return Result.Failure("Phòng không tồn tại hoặc bạn không có quyền.");

        room.Status = status;
        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property).FirstOrDefaultAsync(r => r.Id == id && r.Property.LandlordId == landlordId);
        if (room == null) return Result.Failure("Phòng không tồn tại hoặc bạn không có quyền.");

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static RoomResponseDto MapToDto(Room r)
    {
        var images = string.IsNullOrEmpty(r.ImagesJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(r.ImagesJson)!;

        return new RoomResponseDto(
            r.Id,
            r.PropertyId,
            r.RoomNumber,
            r.Floor,
            r.Area,
            r.MonthlyRent,
            r.ElectricPrice,
            r.WaterPrice,
            r.WifiPrice,
            r.GarbagePrice,
            r.MaxOccupancy,
            r.Status.ToString(),
            r.Property?.Name ?? "",
            r.Property?.District ?? "",
            r.Property?.City ?? "",
            r.Property?.Address ?? "",
            r.Property?.Lat ?? 0,
            r.Property?.Lng ?? 0,
            images
        );
    }
}
