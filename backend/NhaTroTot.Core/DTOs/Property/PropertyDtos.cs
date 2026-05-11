using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Property;

public record CreatePropertyDto(
    [Required] string Name,
    [Required] string Address,
    [Required] string District,
    [Required] string City,
    double Lat,
    double Lng,
    string? Description
);

public record UpdatePropertyDto(
    [Required] string Name,
    [Required] string Address,
    [Required] string District,
    [Required] string City,
    double Lat,
    double Lng,
    string? Description
);

public record PropertyResponseDto(
    int Id,
    int LandlordId,
    string Name,
    string Address,
    string District,
    string City,
    double Lat,
    double Lng,
    string? Description,
    int RoomCount
);
