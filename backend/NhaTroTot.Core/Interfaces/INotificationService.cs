using NhaTroTot.Core.Entities;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface INotificationService
{
    Task SendPaymentConfirmationAsync(Invoice invoice);
}
