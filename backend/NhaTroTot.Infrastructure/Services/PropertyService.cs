using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Property;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class PropertyService : IPropertyService
{
    private readonly AppDbContext _db;

    public PropertyService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<PropertyResponseDto>>> GetAllByLandlordAsync(int landlordId)
    {
        var properties = await _db.Properties
            .Where(p => p.LandlordId == landlordId)
            .Include(p => p.Rooms)
            .ToListAsync();

        var dtos = properties.Select(MapToDto).ToList();
        return Result<List<PropertyResponseDto>>.Success(dtos);
    }

    public async Task<Result<PropertyResponseDto>> GetByIdAsync(int id, int landlordId)
    {
        var property = await _db.Properties
            .Include(p => p.Rooms)
            .FirstOrDefaultAsync(p => p.Id == id && p.LandlordId == landlordId);

        if (property == null) return Result<PropertyResponseDto>.Failure("Không tìm thấy khu trọ.");

        return Result<PropertyResponseDto>.Success(MapToDto(property));
    }

    public async Task<Result<PropertyResponseDto>> CreateAsync(CreatePropertyDto dto, int landlordId)
    {
        var property = new Property
        {
            LandlordId = landlordId,
            Name = dto.Name,
            Address = dto.Address,
            District = dto.District,
            City = dto.City,
            Lat = dto.Lat,
            Lng = dto.Lng,
            Description = dto.Description
        };

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        return Result<PropertyResponseDto>.Success(MapToDto(property));
    }

    public async Task<Result<PropertyResponseDto>> UpdateAsync(int id, UpdatePropertyDto dto, int landlordId)
    {
        var property = await _db.Properties
            .Include(p => p.Rooms)
            .FirstOrDefaultAsync(p => p.Id == id && p.LandlordId == landlordId);

        if (property == null) return Result<PropertyResponseDto>.Failure("Không tìm thấy khu trọ.");

        property.Name = dto.Name;
        property.Address = dto.Address;
        property.District = dto.District;
        property.City = dto.City;
        property.Lat = dto.Lat;
        property.Lng = dto.Lng;
        property.Description = dto.Description;

        await _db.SaveChangesAsync();

        return Result<PropertyResponseDto>.Success(MapToDto(property));
    }

    public async Task<Result> DeleteAsync(int id, int landlordId)
    {
        var property = await _db.Properties
            .Include(p => p.Rooms)
            .FirstOrDefaultAsync(p => p.Id == id && p.LandlordId == landlordId);

        if (property == null) return Result.Failure("Không tìm thấy khu trọ.");
        
        if (property.Rooms.Any()) return Result.Failure("Không thể xóa khu trọ đang có phòng.");

        _db.Properties.Remove(property);
        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static PropertyResponseDto MapToDto(Property p)
    {
        return new PropertyResponseDto(
            p.Id,
            p.LandlordId,
            p.Name,
            p.Address,
            p.District,
            p.City,
            p.Lat,
            p.Lng,
            p.Description,
            p.Rooms?.Count ?? 0
        );
    }
}
