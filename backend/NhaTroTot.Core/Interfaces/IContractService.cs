using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Contract;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IContractService
{
    Task<Result<List<ContractResponseDto>>> GetByLandlordAsync(int landlordId);
    Task<Result<List<ContractResponseDto>>> GetByTenantAsync(int tenantId);
    Task<Result<ContractResponseDto>> GetByIdAsync(int id, int userId, string role);
    Task<Result<ContractResponseDto>> CreateAsync(CreateContractDto dto, int landlordId);
    Task<Result> TerminateAsync(int id, int landlordId);
}
