# .agent-skills/database.md — Code First EF Core 8

## Nguyên tắc vàng

> KHÔNG bao giờ tạo bảng bằng tay trong SQL hay pgAdmin.
> Mọi thay đổi schema → sửa Entity C# → tạo Migration → Update DB.

---

## Quy trình thêm/sửa Entity

### Bước 1 — Sửa hoặc tạo Entity trong `NhaTroTot.Core\Entities\`

```csharp
// Thêm property mới vào entity hiện có:
public class Room
{
    // ... existing properties ...
    public string? VideoUrl { get; set; }  // ← thêm mới
}

// Hoặc tạo file entity mới hoàn toàn
```

### Bước 2 — Đăng ký trong AppDbContext (nếu là Entity mới)

```csharp
// NhaTroTot.Infrastructure\Data\AppDbContext.cs
public DbSet<TênEntity> TênEntities => Set<TênEntity>();

// Và trong OnModelCreating nếu cần config:
builder.Entity<TênEntity>().ToTable("tên_bảng_snake_case");
builder.Entity<TênEntity>().Property(x => x.TiềnField).HasPrecision(18, 0);
```

### Bước 3 — Tạo Migration (PowerShell, từ thư mục `backend\`)

```powershell
dotnet ef migrations add <TênMigration> `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api
```

**Quy tắc đặt tên Migration:**

```
InitialCreate              ← migration đầu tiên
AddPaymentsTable           ← thêm bảng mới
AddVideoUrlToRooms         ← thêm cột vào bảng có sẵn
ChangeInvoiceStatusToEnum  ← thay đổi kiểu dữ liệu
AddIndexOnRoomStatus       ← thêm index
```

### Bước 4 — Kiểm tra file Migration vừa tạo

```csharp
// Migrations\YYYYMMDDHHMMSS_TênMigration.cs
// Đọc Up() và Down() để đảm bảo đúng ý định
// Nếu sai → xóa file migration, sửa Entity, tạo lại
```

### Bước 5 — Apply migration

```powershell
dotnet ef database update `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api
```

### Bước 6 — Commit

```powershell
git add .
git commit -m "chore(db): migration <TênMigration>"
git push origin develop
```

---

## AppDbContext đầy đủ

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Entities;

namespace NhaTroTot.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Property>           Properties          => Set<Property>();
    public DbSet<Room>               Rooms               => Set<Room>();
    public DbSet<Contract>           Contracts           => Set<Contract>();
    public DbSet<MeterReading>       MeterReadings       => Set<MeterReading>();
    public DbSet<Invoice>            Invoices            => Set<Invoice>();
    public DbSet<Payment>            Payments            => Set<Payment>();
    public DbSet<RoommateProfile>    RoommateProfiles    => Set<RoommateProfile>();
    public DbSet<MaintenanceTicket>  MaintenanceTickets  => Set<MaintenanceTicket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Đổi tên bảng Identity sang snake_case
        builder.Entity<User>().ToTable("users");
        builder.Entity<IdentityRole<int>>().ToTable("roles");
        builder.Entity<IdentityUserRole<int>>().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<int>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<int>>().ToTable("user_logins");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("role_claims");
        builder.Entity<IdentityUserToken<int>>().ToTable("user_tokens");

        // Business tables
        builder.Entity<Property>().ToTable("properties");
        builder.Entity<Room>().ToTable("rooms");
        builder.Entity<Contract>().ToTable("contracts");
        builder.Entity<MeterReading>().ToTable("meter_readings");
        builder.Entity<Invoice>().ToTable("invoices");
        builder.Entity<Payment>().ToTable("payments");
        builder.Entity<RoommateProfile>().ToTable("roommate_profiles");
        builder.Entity<MaintenanceTicket>().ToTable("maintenance_tickets");

        // Precision cho mọi field decimal (tiền VND — không có xu)
        var decimalProps = new[]
        {
            typeof(Room), typeof(Contract), typeof(Invoice), typeof(Payment), typeof(RoommateProfile)
        };
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            foreach (var prop in entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                prop.SetPrecision(18);
                prop.SetScale(0);
            }
        }

        // Indexes
        builder.Entity<Room>()
            .HasIndex(r => new { r.PropertyId, r.Status })
            .HasDatabaseName("idx_rooms_property_status");

        builder.Entity<Invoice>()
            .HasIndex(i => new { i.ContractId, i.Month, i.Year })
            .IsUnique()
            .HasDatabaseName("idx_invoice_contract_month_year");

        builder.Entity<Payment>()
            .HasIndex(p => p.SePayTransactionId)
            .HasDatabaseName("idx_payments_sepay_txn");
    }
}
```

---

## Seed Data (Development)

```csharp
// Chạy seed khi startup trong Development mode
// NhaTroTot.Infrastructure\Data\DbSeeder.cs

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        await db.Database.MigrateAsync(); // Auto-apply pending migrations

        // Seed landlord demo
        if (!db.Users.Any())
        {
            var landlord = new User
            {
                UserName = "landlord@demo.com",
                Email = "landlord@demo.com",
                FullName = "Nguyễn Văn A (Chủ trọ)",
                Role = UserRole.Landlord,
                EmailConfirmed = true
            };
            await userMgr.CreateAsync(landlord, "Demo@123456");

            var tenant = new User
            {
                UserName = "tenant@demo.com",
                Email = "tenant@demo.com",
                FullName = "Trần Thị B (Sinh viên)",
                Role = UserRole.Tenant,
                EmailConfirmed = true
            };
            await userMgr.CreateAsync(tenant, "Demo@123456");
        }
    }
}
```

---

## Lỗi thường gặp & cách fix

| Lỗi                          | Nguyên nhân                        | Fix                                                |
| ---------------------------- | ---------------------------------- | -------------------------------------------------- |
| `Unable to create migration` | Startup project sai                | Thêm `--startup-project NhaTroTot.Api`             |
| `No connection string`       | appsettings.Development.json thiếu | Kiểm tra `ASPNETCORE_ENVIRONMENT=Development`      |
| `Relation already exists`    | Apply migration 2 lần              | `dotnet ef database update` idempotent — không sao |
| `decimal precision` lỗi      | Quên set precision                 | Dùng đoạn auto-set precision trong OnModelCreating |
| `Npgsql` timeout             | Docker chưa ready                  | `docker compose up -d postgres && Start-Sleep 5`   |
