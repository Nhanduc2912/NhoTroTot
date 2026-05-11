using NhaTroTot.Core.Enums;
using System;
using System.Collections.Generic;

namespace NhaTroTot.Core.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public int RoomId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal RentAmount { get; set; }
    public decimal ElectricAmount { get; set; }
    public decimal WaterAmount { get; set; }
    public decimal WifiAmount { get; set; }
    public decimal GarbageAmount { get; set; }
    public decimal OtherAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Contract Contract { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
