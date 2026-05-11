using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Invoice;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IInvoiceService
{
    Task<Result<InvoiceResponseDto>> GenerateFromMeterAsync(int meterId, int landlordId);
    Task<Result<List<InvoiceResponseDto>>> GetByLandlordAsync(int landlordId);
    Task<Result<List<InvoiceResponseDto>>> GetByTenantAsync(int tenantId);
    Task<Result<InvoiceResponseDto>> GetByIdAsync(int id, int userId, string role);
}
