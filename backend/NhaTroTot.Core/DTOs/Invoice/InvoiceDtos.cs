using System;

namespace NhaTroTot.Core.DTOs.Invoice;

public record InvoiceResponseDto(
    int Id,
    int ContractId,
    int RoomId,
    string RoomNumber,
    string TenantName,
    int Month,
    int Year,
    decimal RentAmount,
    decimal ElectricAmount,
    decimal WaterAmount,
    decimal WifiAmount,
    decimal GarbageAmount,
    decimal OtherAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    string Status,
    DateTime DueDate,
    DateTime? PaidAt,
    DateTime CreatedAt
);
