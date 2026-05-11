using NhaTroTot.Core.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Contract;

public record CreateContractDto(
    [Required] int RoomId,
    [Required] int TenantId,
    [Required] DateTime StartDate,
    DateTime? EndDate,
    [Required] decimal DepositAmount
);

public record ContractResponseDto(
    int Id,
    int RoomId,
    int TenantId,
    string TenantName,
    string TenantEmail,
    string RoomNumber,
    string PropertyName,
    DateTime StartDate,
    DateTime? EndDate,
    decimal DepositAmount,
    string Status,
    DateTime SignedAt
);
