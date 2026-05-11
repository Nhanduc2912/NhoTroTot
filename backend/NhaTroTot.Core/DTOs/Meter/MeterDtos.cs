using System;
using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Meter;

public record CreateMeterDto(
    [Required] int RoomId,
    [Required] DateTime ReadingDate,
    [Required] decimal ElectricOld,
    [Required] decimal ElectricNew,
    [Required] decimal WaterOld,
    [Required] decimal WaterNew
);

public record MeterResponseDto(
    int Id,
    int RoomId,
    string RoomNumber,
    DateTime ReadingDate,
    decimal ElectricOld,
    decimal ElectricNew,
    decimal WaterOld,
    decimal WaterNew,
    string? OcrImageUrl,
    float OcrConfidence,
    int CreatedById,
    DateTime CreatedAt
);
