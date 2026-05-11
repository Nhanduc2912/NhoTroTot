using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Interfaces;
using System;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class NotificationService : INotificationService
{
    public Task SendPaymentConfirmationAsync(Invoice invoice)
    {
        Console.WriteLine($"[Notification] Sent payment confirmation for invoice {invoice.Id}");
        return Task.CompletedTask;
    }
}
