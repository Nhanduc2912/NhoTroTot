namespace NhaTroTot.Core.DTOs.Payment;

public record SePayWebhookDto(
    int Id,
    string Gateway,
    string TransactionDate,
    string AccountNumber,
    string? Code,
    string? Content,
    decimal TransferAmount,
    decimal Accumulated,
    string? ReferenceCode,
    string? Description,
    string TransferType,
    string? SubAccount
);

public record PaymentInitDto(
    string AccountNumber,
    string BankName,
    decimal Amount,
    string Content,
    string QrImageUrl
);

public record CreatePaymentRequestDto(
    int InvoiceId
);
