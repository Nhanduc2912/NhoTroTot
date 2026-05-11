using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Contract;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class ContractService : IContractService
{
    private readonly AppDbContext _db;

    public ContractService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<ContractResponseDto>>> GetByLandlordAsync(int landlordId)
    {
        var contracts = await _db.Contracts
            .Include(c => c.Room).ThenInclude(r => r.Property)
            .Include(c => c.Tenant)
            .Where(c => c.Room.Property.LandlordId == landlordId)
            .OrderByDescending(c => c.SignedAt)
            .ToListAsync();

        return Result<List<ContractResponseDto>>.Success(contracts.Select(MapToDto).ToList());
    }

    public async Task<Result<List<ContractResponseDto>>> GetByTenantAsync(int tenantId)
    {
        var contracts = await _db.Contracts
            .Include(c => c.Room).ThenInclude(r => r.Property)
            .Include(c => c.Tenant)
            .Where(c => c.TenantId == tenantId)
            .OrderByDescending(c => c.SignedAt)
            .ToListAsync();

        return Result<List<ContractResponseDto>>.Success(contracts.Select(MapToDto).ToList());
    }

    public async Task<Result<ContractResponseDto>> GetByIdAsync(int id, int userId, string role)
    {
        var contract = await _db.Contracts
            .Include(c => c.Room).ThenInclude(r => r.Property)
            .Include(c => c.Tenant)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract == null) return Result<ContractResponseDto>.Failure("Không tìm thấy hợp đồng.");

        if (role == "Landlord" && contract.Room.Property.LandlordId != userId)
        {
            return Result<ContractResponseDto>.Failure("Bạn không có quyền truy cập hợp đồng này.");
        }
        if (role == "Tenant" && contract.TenantId != userId)
        {
            return Result<ContractResponseDto>.Failure("Bạn không có quyền truy cập hợp đồng này.");
        }

        return Result<ContractResponseDto>.Success(MapToDto(contract));
    }

    public async Task<Result<ContractResponseDto>> CreateAsync(CreateContractDto dto, int landlordId)
    {
        var room = await _db.Rooms.Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == dto.RoomId && r.Property.LandlordId == landlordId);

        if (room == null) return Result<ContractResponseDto>.Failure("Phòng không tồn tại hoặc bạn không có quyền.");
        if (room.Status == RoomStatus.Maintenance) return Result<ContractResponseDto>.Failure("Phòng đang sửa chữa, không thể cho thuê.");

        var activeContract = await _db.Contracts.AnyAsync(c => c.RoomId == dto.RoomId && c.Status == ContractStatus.Active);
        if (activeContract) return Result<ContractResponseDto>.Failure("Phòng này đang có hợp đồng active.");

        var tenant = await _db.Users.FirstOrDefaultAsync(u => u.Id == dto.TenantId && u.Role == UserRole.Tenant);
        if (tenant == null) return Result<ContractResponseDto>.Failure("Người thuê không tồn tại hoặc sai role.");

        var contract = new Contract
        {
            RoomId = dto.RoomId,
            TenantId = dto.TenantId,
            StartDate = dto.StartDate.ToUniversalTime(),
            EndDate = dto.EndDate?.ToUniversalTime(),
            DepositAmount = dto.DepositAmount,
            Status = ContractStatus.Active,
            SignedAt = DateTime.UtcNow
        };

        room.Status = RoomStatus.Occupied;

        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync();

        contract.Room = room;
        contract.Tenant = tenant;

        return Result<ContractResponseDto>.Success(MapToDto(contract));
    }

    public async Task<Result> TerminateAsync(int id, int landlordId)
    {
        var contract = await _db.Contracts.Include(c => c.Room).ThenInclude(r => r.Property)
            .FirstOrDefaultAsync(c => c.Id == id && c.Room.Property.LandlordId == landlordId);

        if (contract == null) return Result.Failure("Không tìm thấy hợp đồng hoặc bạn không có quyền.");

        contract.Status = ContractStatus.Terminated;
        contract.EndDate = DateTime.UtcNow;
        
        // Optional: Update room status back to available if no other active contracts exist
        var otherActiveContracts = await _db.Contracts.AnyAsync(c => c.RoomId == contract.RoomId && c.Id != id && c.Status == ContractStatus.Active);
        if (!otherActiveContracts)
        {
            contract.Room.Status = RoomStatus.Available;
        }

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static ContractResponseDto MapToDto(Contract c)
    {
        return new ContractResponseDto(
            c.Id,
            c.RoomId,
            c.TenantId,
            c.Tenant?.FullName ?? "",
            c.Tenant?.Email ?? "",
            c.Room?.RoomNumber ?? "",
            c.Room?.Property?.Name ?? "",
            c.StartDate,
            c.EndDate,
            c.DepositAmount,
            c.Status.ToString(),
            c.SignedAt
        );
    }
}
