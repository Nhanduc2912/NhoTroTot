using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Meter;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class MeterService : IMeterService
{
    private readonly AppDbContext _db;

    public MeterService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<MeterResponseDto>> CreateAsync(CreateMeterDto dto, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == dto.RoomId && r.Property.LandlordId == landlordId);

        if (room == null) return Result<MeterResponseDto>.Failure("Không tìm thấy phòng hoặc bạn không có quyền.");

        var meter = new MeterReading
        {
            RoomId = dto.RoomId,
            ReadingDate = dto.ReadingDate.ToUniversalTime(),
            ElectricOld = dto.ElectricOld,
            ElectricNew = dto.ElectricNew,
            WaterOld = dto.WaterOld,
            WaterNew = dto.WaterNew,
            CreatedById = landlordId,
            CreatedAt = DateTime.UtcNow
        };

        _db.MeterReadings.Add(meter);
        await _db.SaveChangesAsync();

        meter.Room = room;

        return Result<MeterResponseDto>.Success(MapToDto(meter));
    }

    public async Task<Result<List<MeterResponseDto>>> GetByRoomAsync(int roomId, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == roomId && r.Property.LandlordId == landlordId);

        if (room == null) return Result<List<MeterResponseDto>>.Failure("Không tìm thấy phòng hoặc bạn không có quyền.");

        var meters = await _db.MeterReadings
            .Include(m => m.Room)
            .Where(m => m.RoomId == roomId)
            .OrderByDescending(m => m.ReadingDate)
            .ToListAsync();

        return Result<List<MeterResponseDto>>.Success(meters.Select(MapToDto).ToList());
    }

    private static MeterResponseDto MapToDto(MeterReading m)
    {
        return new MeterResponseDto(
            m.Id,
            m.RoomId,
            m.Room?.RoomNumber ?? "",
            m.ReadingDate,
            m.ElectricOld,
            m.ElectricNew,
            m.WaterOld,
            m.WaterNew,
            m.OcrImageUrl,
            m.OcrConfidence,
            m.CreatedById,
            m.CreatedAt
        );
    }
}
