using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Payment;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly INotificationService _notificationService;

    public PaymentService(AppDbContext db, IConfiguration config, INotificationService notificationService)
    {
        _db = db;
        _config = config;
        _notificationService = notificationService;
    }

    public async Task<Result<PaymentInitDto>> CreatePaymentInfoAsync(int invoiceId, int tenantId)
    {
        var invoice = await _db.Invoices
            .Include(i => i.Contract)
            .FirstOrDefaultAsync(i => i.Id == invoiceId && i.Contract.TenantId == tenantId);

        if (invoice == null) return Result<PaymentInitDto>.Failure("Không tìm thấy hóa đơn hoặc không có quyền.");
        if (invoice.Status == InvoiceStatus.Paid) return Result<PaymentInitDto>.Failure("Hóa đơn đã thanh toán.");

        var accountNumber = _config["SePay:AccountNumber"]!;
        var bankCode = _config["SePay:BankCode"]!;
        var content = $"NHATRO {invoice.Id}";

        var amountToPay = invoice.TotalAmount - invoice.PaidAmount;

        var qrUrl = $"https://qr.sepay.vn/img?acc={accountNumber}" +
                    $"&bank={bankCode}" +
                    $"&amount={amountToPay}" +
                    $"&des={Uri.EscapeDataString(content)}" +
                    $"&template=compact";

        return Result<PaymentInitDto>.Success(new PaymentInitDto(
            accountNumber,
            bankCode, // Usually MB Bank but we can just return bankCode
            amountToPay,
            content,
            qrUrl
        ));
    }

    public async Task<Result> ProcessWebhookAsync(SePayWebhookDto dto)
    {
        if (dto.TransferType != "in") return Result.Success();

        var match = Regex.Match(dto.Content ?? "", @"NHATRO\s+(\d+)", RegexOptions.IgnoreCase);
        if (!match.Success) return Result.Success(); // Not our system's transfer

        if (!int.TryParse(match.Groups[1].Value, out int invoiceId)) return Result.Success();

        var invoice = await _db.Invoices
            .Include(i => i.Contract).ThenInclude(c => c.Tenant)
            .FirstOrDefaultAsync(i => i.Id == invoiceId);

        if (invoice == null || invoice.Status == InvoiceStatus.Paid) return Result.Success();

        var payment = new Payment
        {
            InvoiceId = invoiceId,
            Amount = dto.TransferAmount,
            Method = "SePay",
            SePayTransactionId = dto.ReferenceCode,
            TransferContent = dto.Content,
            Status = PaymentStatus.Success,
            CreatedAt = DateTime.UtcNow
        };
        _db.Payments.Add(payment);

        invoice.PaidAmount += dto.TransferAmount;
        invoice.Status = invoice.PaidAmount >= invoice.TotalAmount ? InvoiceStatus.Paid : InvoiceStatus.PartialPaid;

        if (invoice.Status == InvoiceStatus.Paid)
        {
            invoice.PaidAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        _ = _notificationService.SendPaymentConfirmationAsync(invoice);

        return Result.Success();
    }

    public async Task<Result<string>> GetPaymentStatusAsync(int invoiceId, int tenantId)
    {
        var invoice = await _db.Invoices
            .Include(i => i.Contract)
            .FirstOrDefaultAsync(i => i.Id == invoiceId && i.Contract.TenantId == tenantId);

        if (invoice == null) return Result<string>.Failure("Không tìm thấy hóa đơn hoặc không có quyền.");

        return Result<string>.Success(invoice.Status.ToString());
    }
}
