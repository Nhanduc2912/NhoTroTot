using NhaTroTot.Core.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Room;

public record CreateRoomDto(
    [Required] int PropertyId,
    [Required] string RoomNumber,
    [Required] int Floor,
    [Required] double Area,
    [Required] decimal MonthlyRent,
    [Required] decimal ElectricPrice,
    [Required] decimal WaterPrice,
    [Required] decimal WifiPrice,
    [Required] decimal GarbagePrice,
    [Required] int MaxOccupancy,
    List<string>? Images
);

public record UpdateRoomDto(
    [Required] string RoomNumber,
    [Required] int Floor,
    [Required] double Area,
    [Required] decimal MonthlyRent,
    [Required] decimal ElectricPrice,
    [Required] decimal WaterPrice,
    [Required] decimal WifiPrice,
    [Required] decimal GarbagePrice,
    [Required] int MaxOccupancy,
    List<string>? Images
);

public record UpdateRoomStatusDto(
    [Required] RoomStatus Status
);

public record RoomResponseDto(
    int Id, 
    int PropertyId,
    string RoomNumber, 
    int Floor, 
    double Area,
    decimal MonthlyRent, 
    decimal ElectricPrice, 
    decimal WaterPrice,
    decimal WifiPrice,
    decimal GarbagePrice,
    int MaxOccupancy,
    string Status, 
    string PropertyName, 
    string District,
    string City,
    string Address,
    double Lat, 
    double Lng, 
    List<string> Images
);

public record RoomFilterDto(
    string? District, 
    decimal? MinPrice, 
    decimal? MaxPrice,
    string? Status, 
    int Page = 1, 
    int PageSize = 12
);

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
