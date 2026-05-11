# .agent-skills/backend.md — ASP.NET Core 8 · Code First

## Solution Structure

```
backend\
├── NhaTroTot.Api\           ← Controllers, Program.cs, startup
├── NhaTroTot.Core\          ← Entities, DTOs, Interfaces, Enums
└── NhaTroTot.Infrastructure\ ← DbContext, Migrations, Services
```

---

## Program.cs chuẩn

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NhaTroTot.Core.Entities;
using NhaTroTot.Infrastructure.Data;
using NhaTroTot.Infrastructure.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Database — Code First
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<User, IdentityRole<int>>(opt =>
{
    opt.Password.RequireDigit = true;
    opt.Password.RequiredLength = 8;
    opt.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT
var jwt = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwt["SecretKey"]!))
    };
});

// CORS — cho phép Frontend dev
builder.Services.AddCors(opt => opt.AddPolicy("DevPolicy", p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyMethod()
     .AllowAnyHeader()
     .AllowCredentials()));

// Services
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddHttpClient<IAiProxyService, AiProxyService>(c =>
    c.BaseAddress = new Uri(builder.Configuration["AiService:BaseUrl"]!));
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Auto migrate + seed on startup
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DevPolicy");
app.UseAuthentication();
app.UseAuthorization();

// Static files cho ảnh OCR upload
app.UseStaticFiles();

app.MapControllers();
app.Run();
```

---

## Result Pattern (dùng nhất quán)

```csharp
// NhaTroTot.Core\Common\Result.cs
public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Value { get; private set; }
    public string? Error { get; private set; }

    private Result(bool success, T? value, string? error)
    {
        IsSuccess = success; Value = value; Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    private Result(bool s, string? e) { IsSuccess = s; Error = e; }
    public static Result Success() => new(true, null);
    public static Result Failure(string error) => new(false, error);
}
```

---

## Controller template chuẩn

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs;
using NhaTroTot.Core.Interfaces;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(IRoomService roomService, ILogger<RoomsController> logger)
    {
        _roomService = roomService;
        _logger = logger;
    }

    // GET api/rooms — Public
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] RoomFilterDto filter)
    {
        var result = await _roomService.GetAllAsync(filter);
        return Ok(result);
    }

    // GET api/rooms/5
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _roomService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(new { error = result.Error });
        return Ok(result.Value);
    }

    // POST api/rooms — Landlord only
    [HttpPost]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
    {
        var result = await _roomService.CreateAsync(dto, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    // PATCH api/rooms/5/status
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Landlord")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRoomStatusDto dto)
    {
        var result = await _roomService.UpdateStatusAsync(id, dto.Status, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { error = result.Error });
        return NoContent();
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
}
```

---

## InvoiceService — Logic nghiệp vụ cốt lõi

```csharp
// NhaTroTot.Infrastructure\Services\InvoiceService.cs
public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _db;

    public InvoiceService(AppDbContext db) => _db = db;

    public async Task<Result<InvoiceResponseDto>> GenerateFromMeterAsync(int meterId)
    {
        var meter = await _db.MeterReadings
            .Include(m => m.Room)
                .ThenInclude(r => r.Contracts.Where(c => c.Status == ContractStatus.Active))
            .FirstOrDefaultAsync(m => m.Id == meterId);

        if (meter == null) return Result<InvoiceResponseDto>.Failure("Không tìm thấy chỉ số");

        var contract = meter.Room.Contracts.FirstOrDefault();
        if (contract == null) return Result<InvoiceResponseDto>.Failure("Phòng không có hợp đồng active");

        var room = meter.Room;
        var now = DateTime.UtcNow;

        // Tính tiền
        decimal electricCost = (meter.ElectricNew - meter.ElectricOld) * room.ElectricPrice;
        decimal waterCost    = (meter.WaterNew    - meter.WaterOld)    * room.WaterPrice;
        decimal subtotal     = contract.MonthlyRent + electricCost + waterCost
                             + room.WifiPrice + room.GarbagePrice;

        // Làm tròn lên 1.000 VND
        decimal total = Math.Ceiling(subtotal / 1000) * 1000;

        // Kiểm tra đã có hóa đơn tháng này chưa
        bool exists = await _db.Invoices.AnyAsync(i =>
            i.ContractId == contract.Id &&
            i.Month == now.Month &&
            i.Year == now.Year);

        if (exists) return Result<InvoiceResponseDto>.Failure("Hóa đơn tháng này đã tồn tại");

        var invoice = new Invoice
        {
            ContractId     = contract.Id,
            RoomId         = room.Id,
            Month          = now.Month,
            Year           = now.Year,
            RentAmount     = contract.MonthlyRent,
            ElectricAmount = electricCost,
            WaterAmount    = waterCost,
            WifiAmount     = room.WifiPrice,
            GarbageAmount  = room.GarbagePrice,
            OtherAmount    = 0,
            TotalAmount    = total,
            DueDate        = new DateTime(now.Year, now.Month, 10).AddMonths(1),
            Status         = InvoiceStatus.Unpaid
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        return Result<InvoiceResponseDto>.Success(invoice.ToResponseDto());
    }
}
```

---

## SePay Webhook Handler

```csharp
// Controllers/PaymentsController.cs
[HttpPost("webhook")]
[AllowAnonymous]  // ← KHÔNG Authorize — SePay gọi từ ngoài
public async Task<IActionResult> SePayWebhook([FromBody] SePayWebhookDto dto)
{
    // Chỉ xử lý giao dịch tiền vào
    if (dto.TransferType != "in") return Ok();

    // Parse invoiceId từ nội dung CK: "NHATRO 42"
    var match = Regex.Match(dto.Content ?? "", @"NHATRO\s+(\d+)",
        RegexOptions.IgnoreCase);
    if (!match.Success) return Ok(); // Không phải CK của hệ thống → bỏ qua

    if (!int.TryParse(match.Groups[1].Value, out int invoiceId)) return Ok();

    var invoice = await _db.Invoices
        .Include(i => i.Contract).ThenInclude(c => c.Tenant)
        .FirstOrDefaultAsync(i => i.Id == invoiceId);

    if (invoice == null || invoice.Status == InvoiceStatus.Paid) return Ok();

    // Ghi nhận thanh toán
    var payment = new Payment
    {
        InvoiceId           = invoiceId,
        Amount              = dto.TransferAmount,
        Method              = "SePay",
        SePayTransactionId  = dto.ReferenceCode,
        TransferContent     = dto.Content,
        Status              = PaymentStatus.Success,
    };
    _db.Payments.Add(payment);

    invoice.PaidAmount += dto.TransferAmount;
    invoice.Status = invoice.PaidAmount >= invoice.TotalAmount
        ? InvoiceStatus.Paid
        : InvoiceStatus.PartialPaid;
    if (invoice.Status == InvoiceStatus.Paid)
        invoice.PaidAt = DateTime.UtcNow;

    await _db.SaveChangesAsync();

    // Gửi email xác nhận (fire-and-forget)
    _ = _notificationService.SendPaymentConfirmationAsync(invoice);

    return Ok(new { success = true });
}
```

---

## DTOs mẫu

```csharp
// Core\DTOs\Room\
public record CreateRoomDto(
    int PropertyId,
    string RoomNumber,
    int Floor,
    double Area,
    decimal MonthlyRent,
    decimal ElectricPrice,
    decimal WaterPrice,
    decimal WifiPrice,
    decimal GarbagePrice,
    int MaxOccupancy,
    List<string>? Images
);

public record RoomResponseDto(
    int Id, string RoomNumber, int Floor, double Area,
    decimal MonthlyRent, decimal ElectricPrice, decimal WaterPrice,
    string Status, string PropertyName, string District,
    double Lat, double Lng, List<string> Images
);

public record RoomFilterDto(
    string? District, decimal? MinPrice, decimal? MaxPrice,
    string? Status, int Page = 1, int PageSize = 12
);
```

---

## Checklist controller mới

- [ ] Route đúng format `/api/<danh-từ-số-nhiều>`
- [ ] `[Authorize(Roles = "...")]` đúng role
- [ ] Public endpoint có `[AllowAnonymous]`
- [ ] Trả `CreatedAtAction` khi POST thành công
- [ ] Không để business logic trong controller
- [ ] Dùng `GetUserId()` helper để lấy user hiện tại
