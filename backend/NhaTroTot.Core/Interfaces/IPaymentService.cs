using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Payment;
using NhaTroTot.Core.Entities;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IPaymentService
{
    Task<Result<PaymentInitDto>> CreatePaymentInfoAsync(int invoiceId, int tenantId);
    Task<Result> ProcessWebhookAsync(SePayWebhookDto dto);
    Task<Result<string>> GetPaymentStatusAsync(int invoiceId, int tenantId);
}
