using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Interfaces;
using System;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IConfiguration _config;

    public NotificationService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendPaymentConfirmationAsync(Invoice invoice)
    {
        var smtp = _config.GetSection("Smtp");
        var host = smtp["Host"];
        var user = smtp["Username"];
        var pass = smtp["Password"];

        if (string.IsNullOrEmpty(user) || user == "your@gmail.com")
        {
            Console.WriteLine($"[Notification] Email notification skipped for invoice {invoice.Id} (SMTP not configured)");
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("NhàTrọ Tốt", user));
            message.To.Add(new MailboxAddress(invoice.Contract.Tenant.FullName, invoice.Contract.Tenant.Email));
            message.Subject = $"[NhàTrọ Tốt] Xác nhận thanh toán hóa đơn T{invoice.Month}/{invoice.Year}";

            message.Body = new TextPart("plain")
            {
                Text = $"Chào {invoice.Contract.Tenant.FullName},\n\nHệ thống đã ghi nhận thanh toán {invoice.PaidAmount:N0} VND cho hóa đơn tháng {invoice.Month}/{invoice.Year}.\nTrạng thái hiện tại: {invoice.Status}.\n\nCảm ơn bạn đã sử dụng dịch vụ!"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(host, int.Parse(smtp["Port"] ?? "587"), MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(user, pass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            
            Console.WriteLine($"[Notification] Email sent for invoice {invoice.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Notification] Failed to send email: {ex.Message}");
        }
    }
}
