using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Ticket;
using NhaTroTot.Core.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface ITicketService
{
    Task<Result<TicketResponseDto>> CreateAsync(CreateTicketDto dto, int userId);
    Task<Result<List<TicketResponseDto>>> GetByLandlordAsync(int landlordId);
    Task<Result<List<TicketResponseDto>>> GetByTenantAsync(int tenantId);
    Task<Result> UpdateStatusAsync(int id, TicketStatus status, int landlordId);
}
