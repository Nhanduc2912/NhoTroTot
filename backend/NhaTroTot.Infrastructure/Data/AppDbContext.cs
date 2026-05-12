using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Entities;

namespace NhaTroTot.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<RoommateProfile> RoommateProfiles => Set<RoommateProfile>();
    public DbSet<MaintenanceTicket> MaintenanceTickets => Set<MaintenanceTicket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Đặt tên bảng snake_case
        builder.Entity<Property>().ToTable("properties");
        builder.Entity<Room>().ToTable("rooms");
        builder.Entity<Contract>().ToTable("contracts");
        builder.Entity<MeterReading>().ToTable("meter_readings");
        builder.Entity<Invoice>().ToTable("invoices");
        builder.Entity<Payment>().ToTable("payments");
        builder.Entity<RoommateProfile>().ToTable("roommate_profiles");
        builder.Entity<MaintenanceTicket>().ToTable("maintenance_tickets");

        // Precision cho decimal (tiền VND)
        builder.Entity<Room>().Property(r => r.MonthlyRent).HasPrecision(18, 0);
        builder.Entity<Room>().Property(r => r.ElectricPrice).HasPrecision(18, 0);
        builder.Entity<Room>().Property(r => r.WaterPrice).HasPrecision(18, 0);
        builder.Entity<Room>().Property(r => r.WifiPrice).HasPrecision(18, 0);
        builder.Entity<Room>().Property(r => r.GarbagePrice).HasPrecision(18, 0);

        builder.Entity<Contract>().Property(c => c.DepositAmount).HasPrecision(18, 0);

        builder.Entity<MeterReading>().Property(m => m.ElectricOld).HasPrecision(18, 2);
        builder.Entity<MeterReading>().Property(m => m.ElectricNew).HasPrecision(18, 2);
        builder.Entity<MeterReading>().Property(m => m.WaterOld).HasPrecision(18, 2);
        builder.Entity<MeterReading>().Property(m => m.WaterNew).HasPrecision(18, 2);

        builder.Entity<Invoice>().Property(i => i.RentAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.ElectricAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.WaterAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.WifiAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.GarbageAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.OtherAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.TotalAmount).HasPrecision(18, 0);
        builder.Entity<Invoice>().Property(i => i.PaidAmount).HasPrecision(18, 0);

        builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 0);

        builder.Entity<RoommateProfile>().Property(r => r.Budget).HasPrecision(18, 0);

        // Disable cascade delete globally
        foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
