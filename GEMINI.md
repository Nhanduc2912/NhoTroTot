# GEMINI.md — NhàTrọ Tốt Platform · AI Agent Context

> **ĐỌC FILE NÀY TRƯỚC KHI LÀM BẤT CỨ ĐIỀU GÌ.**
> File này là "bộ não" của project — áp dụng cho Gemini CLI, Claude Code, Cursor, Copilot và mọi AI agent.

---

## 0. Quy tắc AI Agent (QUAN TRỌNG NHẤT)

### Sau khi hoàn thành MỖI chức năng → AUTO COMMIT lên GitHub

AI agent BẮT BUỘC phải chạy các lệnh sau sau khi hoàn thành một feature/task:

```powershell
# Windows PowerShell — chạy từ root repo
git add .
git commit -m "<type>(<scope>): <mô tả ngắn bằng tiếng Việt>"
git push origin develop
```

**Format commit message:**

```
feat(rooms): thêm API lấy danh sách phòng có filter
fix(invoice): sửa công thức tính tiền điện sai khi chỉ số = 0
feat(ocr): tích hợp EasyOCR với tiền xử lý OpenCV
feat(auth): JWT login + refresh token
chore(db): migration thêm bảng Payments
docs(progress): cập nhật PROGRESS.md sau khi xong auth
```

**Types:** `feat` | `fix` | `chore` | `docs` | `refactor` | `test`

**Scopes:** `auth` | `rooms` | `tenants` | `contracts` | `meters` | `invoices` | `payments` | `ocr` | `matching` | `reports` | `db` | `frontend` | `ai-service`

### Sau commit → Cập nhật PROGRESS.md

Sau mỗi commit, agent phải cập nhật file `PROGRESS.md` ở root:

- Đánh dấu task vừa làm xong: `[ ]` → `[x]`
- Ghi thời gian hoàn thành
- Ghi số commit hash (7 ký tự đầu)
- Ghi note nếu có vấn đề gì cần lưu ý

### Quy trình làm việc của Agent

```
1. Đọc PROGRESS.md → xác định task tiếp theo chưa làm
2. Đọc .agent-skills/<domain>.md liên quan
3. Viết code theo đúng conventions trong file này
4. Test thủ công hoặc viết unit test đơn giản
5. git add . && git commit && git push
6. Cập nhật PROGRESS.md
7. Báo cáo: "✅ Xong [tên task]. Commit: abc1234. Task tiếp theo: [tên task]"
```

---

## 1. Thông tin Project

| Mục                 | Giá trị                                  |
| ------------------- | ---------------------------------------- |
| **Tên**             | NhàTrọ Tốt                               |
| **Repo**            | https://github.com/Nhanduc2912/NhoTroTot |
| **OS Dev**          | Windows 11                               |
| **Shell**           | PowerShell 7+ (không dùng bash)          |
| **IDE**             | VS Code + Visual Studio 2022             |
| **Branch mặc định** | `develop` (không push thẳng lên `main`)  |

### Luồng nghiệp vụ cốt lõi

```
[Chủ trọ đăng phòng] → [Người thuê tìm & đặt cọc] → [Ký hợp đồng]
     → [Hàng tháng: chốt điện/nước → tạo hóa đơn tự động]
     → [Thanh toán SePay + ngrok webhook → xác nhận realtime]
     → [Trả phòng → kiểm tra tài sản → hoàn cọc]
```

---

## 2. Tech Stack

| Layer      | Công nghệ                             | Version             |
| ---------- | ------------------------------------- | ------------------- |
| Frontend   | VueJS 3 + Vite + Tailwind CSS v4      | Vue 3.5, Vite 6     |
| State      | Pinia                                 | 2.x                 |
| Router     | Vue Router 4                          | —                   |
| HTTP       | Axios                                 | 1.x                 |
| Map        | Leaflet.js + OpenStreetMap            | Free, không API key |
| Charts     | Chart.js 4                            | —                   |
| Backend    | ASP.NET Core 8 Web API                | .NET 8 LTS          |
| ORM        | Entity Framework Core 8               | **Code First**      |
| Database   | PostgreSQL 16                         | Docker trên Windows |
| Auth       | JWT Bearer + ASP.NET Identity         | —                   |
| AI Service | Python 3.11 + FastAPI                 | —                   |
| OCR        | EasyOCR + OpenCV                      | —                   |
| Matching   | scikit-learn Cosine Similarity        | —                   |
| Payment    | SePay + ngrok                         | Demo webhook        |
| Email      | MailKit                               | SMTP Gmail          |
| Deploy     | Railway (backend) + Vercel (frontend) | —                   |

---

## 3. Cấu trúc thư mục (Windows paths)

```
C:\Projects\NhoTroTot\          ← hoặc wherever bạn clone
│
├── GEMINI.md                   ← file này
├── CLAUDE.md                   ← bản sao GEMINI.md cho Claude Code
├── PROGRESS.md                 ← 🔴 THEO DÕI TIẾN TRÌNH — agent phải cập nhật
├── .agent-skills\
│   ├── backend.md
│   ├── frontend.md
│   ├── ai-service.md
│   ├── database.md
│   └── payment.md
│
├── frontend\                   ← VueJS 3 + Vite + Tailwind
│   ├── src\
│   │   ├── views\
│   │   │   ├── auth\
│   │   │   │   ├── LoginView.vue
│   │   │   │   └── RegisterView.vue
│   │   │   ├── tenant\
│   │   │   │   ├── HomeView.vue          # Tìm phòng + bản đồ
│   │   │   │   ├── RoomDetailView.vue    # Chi tiết phòng
│   │   │   │   ├── RoommateView.vue      # Tìm bạn ghép
│   │   │   │   ├── InvoiceView.vue       # Hóa đơn của tôi
│   │   │   │   └── TicketView.vue        # Báo hỏng
│   │   │   └── landlord\
│   │   │       ├── DashboardView.vue     # Tổng quan
│   │   │       ├── PropertiesView.vue    # Quản lý khu trọ
│   │   │       ├── RoomsView.vue         # Quản lý phòng
│   │   │       ├── TenantsView.vue       # Quản lý khách thuê
│   │   │       ├── MeterView.vue         # Nhập chỉ số điện/nước
│   │   │       ├── InvoicesView.vue      # Danh sách hóa đơn
│   │   │       └── ReportsView.vue       # Báo cáo doanh thu
│   │   ├── components\
│   │   │   ├── common\
│   │   │   │   ├── AppNavbar.vue
│   │   │   │   ├── AppSidebar.vue
│   │   │   │   ├── BaseButton.vue
│   │   │   │   ├── BaseModal.vue
│   │   │   │   ├── BaseTable.vue
│   │   │   │   ├── LoadingSpinner.vue
│   │   │   │   └── StatusBadge.vue
│   │   │   ├── map\
│   │   │   │   └── RoomMap.vue
│   │   │   ├── meter\
│   │   │   │   └── OcrUploader.vue
│   │   │   └── payment\
│   │   │       └── PaymentQR.vue
│   │   ├── stores\
│   │   │   ├── auth.store.js
│   │   │   ├── room.store.js
│   │   │   ├── invoice.store.js
│   │   │   ├── tenant.store.js
│   │   │   └── notification.store.js
│   │   ├── router\
│   │   │   └── index.js
│   │   ├── api\
│   │   │   ├── axios.config.js
│   │   │   ├── auth.api.js
│   │   │   ├── room.api.js
│   │   │   ├── meter.api.js
│   │   │   ├── invoice.api.js
│   │   │   └── payment.api.js
│   │   ├── utils\
│   │   │   ├── currency.js        # formatVND()
│   │   │   ├── date.js            # formatDate()
│   │   │   └── validators.js
│   │   ├── App.vue
│   │   └── main.js
│   ├── .env
│   ├── .env.example
│   ├── vite.config.js
│   ├── tailwind.config.js
│   └── package.json
│
├── backend\                    ← ASP.NET Core 8
│   ├── NhaTroTot.Api\
│   │   ├── Controllers\
│   │   │   ├── AuthController.cs
│   │   │   ├── RoomsController.cs
│   │   │   ├── PropertiesController.cs
│   │   │   ├── TenantsController.cs
│   │   │   ├── ContractsController.cs
│   │   │   ├── MetersController.cs
│   │   │   ├── InvoicesController.cs
│   │   │   ├── PaymentsController.cs
│   │   │   └── ReportsController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── NhaTroTot.Core\         ← Domain layer
│   │   ├── Entities\
│   │   ├── DTOs\
│   │   ├── Interfaces\
│   │   └── Enums\
│   ├── NhaTroTot.Infrastructure\  ← Data layer
│   │   ├── Data\
│   │   │   ├── AppDbContext.cs
│   │   │   └── Migrations\      ← Code First migrations
│   │   ├── Repositories\
│   │   └── Services\
│   │       ├── InvoiceService.cs
│   │       ├── NotificationService.cs
│   │       ├── AiProxyService.cs
│   │       └── PaymentService.cs
│   └── NhaTroTot.sln
│
├── ai-service\                 ← Python FastAPI
│   ├── main.py
│   ├── routers\
│   │   ├── ocr.py
│   │   └── matching.py
│   ├── services\
│   │   ├── ocr_service.py
│   │   └── matching_service.py
│   ├── models\
│   │   └── schemas.py
│   ├── requirements.txt
│   └── venv\                   ← Python virtual env (gitignore)
│
├── docker-compose.yml          ← PostgreSQL + pgAdmin
├── setup.ps1                   ← Windows setup script
├── .gitignore
└── README.md
```

---

## 4. Database — Code First (EF Core 8)

### Nguyên tắc Code First bắt buộc

- **KHÔNG** tạo table thủ công trong SQL
- **LUÔN** định nghĩa Entity → tạo Migration → Update Database
- Migration name phải mô tả rõ: `AddPaymentsTable`, `AddOcrImageUrlToMeterReadings`
- **KHÔNG** xóa migration đã push lên repo — tạo migration mới để rollback

### Lệnh Migration (PowerShell, chạy từ `backend\`)

```powershell
# Tạo migration mới
dotnet ef migrations add <TênMigration> `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api

# Áp dụng migration lên DB
dotnet ef database update `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api

# Xem danh sách migrations
dotnet ef migrations list `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api

# Rollback về migration trước (dev only, không dùng production)
dotnet ef database update <TênMigrationCũ> `
  --project NhaTroTot.Infrastructure `
  --startup-project NhaTroTot.Api
```

### Entities (định nghĩa đầy đủ)

```csharp
// NhaTroTot.Core/Entities/User.cs
public class User : IdentityUser<int>
{
    public string FullName { get; set; } = "";
    public string? CCCD { get; set; }
    public UserRole Role { get; set; }  // Enum: Landlord, Tenant
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Property> Properties { get; set; } = [];
    public ICollection<Contract> Contracts { get; set; } = [];
    public RoommateProfile? RoommateProfile { get; set; }
}

// NhaTroTot.Core/Entities/Property.cs
public class Property
{
    public int Id { get; set; }
    public int LandlordId { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string District { get; set; } = "";
    public string City { get; set; } = "Hồ Chí Minh";
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Landlord { get; set; } = null!;
    public ICollection<Room> Rooms { get; set; } = [];
}

// NhaTroTot.Core/Entities/Room.cs
public class Room
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    public double Area { get; set; }              // m²
    public decimal MonthlyRent { get; set; }      // VND (long-compatible)
    public decimal ElectricPrice { get; set; }    // VND/kWh
    public decimal WaterPrice { get; set; }       // VND/m³
    public decimal WifiPrice { get; set; }
    public decimal GarbagePrice { get; set; }
    public int MaxOccupancy { get; set; } = 2;
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public string? ImagesJson { get; set; }       // JSON array of URLs
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Property Property { get; set; } = null!;
    public ICollection<Contract> Contracts { get; set; } = [];
    public ICollection<MeterReading> MeterReadings { get; set; } = [];
}

// NhaTroTot.Core/Entities/Contract.cs
public class Contract
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int TenantId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal DepositAmount { get; set; }
    public ContractStatus Status { get; set; } = ContractStatus.Active;
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;

    public Room Room { get; set; } = null!;
    public User Tenant { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = [];
}

// NhaTroTot.Core/Entities/MeterReading.cs
public class MeterReading
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public DateTime ReadingDate { get; set; }
    public decimal ElectricOld { get; set; }
    public decimal ElectricNew { get; set; }
    public decimal WaterOld { get; set; }
    public decimal WaterNew { get; set; }
    public string? OcrImageUrl { get; set; }      // path lưu ảnh
    public float OcrConfidence { get; set; }
    public int CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Room Room { get; set; } = null!;
}

// NhaTroTot.Core/Entities/Invoice.cs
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
    public ICollection<Payment> Payments { get; set; } = [];
}

// NhaTroTot.Core/Entities/Payment.cs
public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = "SePay";
    public string? SePayTransactionId { get; set; }
    public string? TransferContent { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Invoice Invoice { get; set; } = null!;
}

// NhaTroTot.Core/Entities/RoommateProfile.cs
public class RoommateProfile
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public decimal Budget { get; set; }
    public string? PreferredDistrict { get; set; }
    public DateTime? MoveInDate { get; set; }
    public int SleepTime { get; set; }            // 0-23 (giờ đi ngủ)
    public int CleanlinessScore { get; set; }     // 1-5
    public int NoiseTolerance { get; set; }       // 1-5
    public bool HasPet { get; set; }
    public bool SmokingAllowed { get; set; }
    public string GenderPreference { get; set; } = "any"; // male|female|any
    public string? Bio { get; set; }
    public bool IsActive { get; set; } = true;

    public User Tenant { get; set; } = null!;
}

// NhaTroTot.Core/Entities/MaintenanceTicket.cs
public class MaintenanceTicket
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int ReportedById { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public Room Room { get; set; } = null!;
}
```

### Enums

```csharp
// NhaTroTot.Core/Enums/
public enum UserRole { Landlord, Tenant }
public enum RoomStatus { Available, Occupied, Maintenance }
public enum ContractStatus { Active, Expired, Terminated }
public enum InvoiceStatus { Unpaid, PartialPaid, Paid, Overdue }
public enum PaymentStatus { Pending, Success, Failed }
public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum TicketPriority { Low, Medium, High, Critical }
```

### AppDbContext

```csharp
// NhaTroTot.Infrastructure/Data/AppDbContext.cs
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
        builder.Entity<Invoice>().Property(i => i.TotalAmount).HasPrecision(18, 0);
        builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 0);
        // (thêm tương tự cho mọi decimal field tiền)
    }
}
```

---

## 5. API Contracts

### Base URL

- Dev: `http://localhost:5000/api`
- AI: `http://localhost:8000`

### Endpoints

```
# Auth
POST   /api/auth/register
POST   /api/auth/login        → { accessToken, refreshToken, user }
POST   /api/auth/refresh
GET    /api/auth/me

# Properties (Khu trọ — Landlord only)
GET    /api/properties        [Landlord]
POST   /api/properties        [Landlord]
PUT    /api/properties/{id}   [Landlord]
DELETE /api/properties/{id}   [Landlord]

# Rooms
GET    /api/rooms?district=&minPrice=&maxPrice=&status=&page=  [Public]
GET    /api/rooms/{id}        [Public]
POST   /api/rooms             [Landlord]
PUT    /api/rooms/{id}        [Landlord]
PATCH  /api/rooms/{id}/status [Landlord]

# Contracts
GET    /api/contracts         [Landlord → tất cả | Tenant → của mình]
GET    /api/contracts/{id}
POST   /api/contracts         [Landlord]
PATCH  /api/contracts/{id}/terminate [Landlord]

# Meters & Invoices
POST   /api/meters            [Landlord] → tạo chỉ số
GET    /api/meters/room/{roomId}
POST   /api/meters/ocr        [Landlord] multipart/form-data → AI OCR
POST   /api/invoices/generate [Landlord] Body: {meterId}
GET    /api/invoices          [Landlord → tất cả | Tenant → của mình]
GET    /api/invoices/{id}

# Payments (SePay)
POST   /api/payments/create   Body: {invoiceId} → {qrData, content, amount}
POST   /api/payments/webhook  [PUBLIC — SePay callback]
GET    /api/payments/status/{invoiceId}

# Reports (Landlord only)
GET    /api/reports/revenue?year=&propertyId=
GET    /api/reports/occupancy?propertyId=
GET    /api/reports/debt       → danh sách phòng đang nợ

# Roommate Matching
GET    /api/roommates?district=&budget=  [Public] → danh sách hồ sơ
POST   /api/roommates/profile [Tenant]   → tạo/cập nhật hồ sơ
GET    /api/roommates/matches [Tenant]   → AI suggest người ghép phù hợp
```

---

## 6. Conventions Code

### VueJS (KHÔNG được vi phạm)

```js
// ✅ Composition API với <script setup>, không TypeScript
<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoomStore } from '@/stores/room.store'

const store = useRoomStore()
const loading = ref(false)
</script>

// ✅ Axios config — gắn token tự động
// src/api/axios.config.js — đã setup sẵn, KHÔNG viết lại
import api from '@/api/axios.config'

// ✅ Format tiền
import { formatVND } from '@/utils/currency'
// {{ formatVND(1500000) }} → "1.500.000 ₫"

// ❌ KHÔNG dùng Options API
// ❌ KHÔNG dùng this.$store (dùng Pinia composable)
// ❌ KHÔNG hardcode URL API
// ❌ KHÔNG dùng CSS thuần (dùng Tailwind utilities)
```

### ASP.NET Core

```csharp
// ✅ Luôn async/await
// ✅ DTOs — không expose Entity
// ✅ Result<T> pattern
// ✅ Tên route: /api/rooms (số nhiều, danh từ)
// ❌ KHÔNG throw Exception nghiệp vụ — dùng Result.Failure()
// ❌ KHÔNG để business logic trong Controller
```

---

## 7. Environment Variables

### `frontend\.env`

```env
VITE_API_BASE_URL=http://localhost:5000/api
VITE_AI_SERVICE_URL=http://localhost:8000
VITE_APP_NAME=NhàTrọ Tốt
```

### `backend\NhaTroTot.Api\appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=nhatrotot_dev;Username=postgres;Password=postgres123"
  },
  "JwtSettings": {
    "SecretKey": "NhaTroTot_SuperSecretKey_ChangeInProd_Min32Chars!",
    "Issuer": "NhaTroTot",
    "Audience": "NhaTroTotUsers",
    "ExpiryMinutes": 60,
    "RefreshExpiryDays": 7
  },
  "AiService": { "BaseUrl": "http://localhost:8000" },
  "SePay": {
    "AccountNumber": "YOUR_ACCOUNT_NUMBER",
    "BankCode": "MB",
    "WebhookSecret": "your_webhook_secret"
  },
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your@gmail.com",
    "Password": "your_app_password_here"
  },
  "FileStorage": {
    "UploadPath": "uploads"
  }
}
```

---

## 8. Business Logic Quan Trọng

### Tính hóa đơn

```
ElectricCost = (ElectricNew - ElectricOld) × ElectricPrice
WaterCost    = (WaterNew    - WaterOld)    × WaterPrice
Total = MonthlyRent + ElectricCost + WaterCost + WifiPrice + GarbagePrice
      → làm tròn lên 1.000 VND: Math.Ceiling(total / 1000) * 1000
```

### SePay nội dung chuyển khoản

```
Format: "NHATRO {invoiceId}"
VD: "NHATRO 42"
→ Webhook parse: Regex.Match(content, @"NHATRO (\d+)")
```

### OCR confidence threshold

```
>= 0.85 → tự động điền, user chỉ confirm
0.5–0.84 → hiển thị kết quả + warning "AI không chắc chắn"
< 0.5   → không điền, yêu cầu nhập tay
```

---

## 9. Git Branch Strategy

```
main        ← chỉ merge khi hoàn chỉnh cho demo/nộp
develop     ← branch làm việc chính của AI agent
feature/xxx ← tính năng lớn (nếu cần)
```

**AI agent luôn push lên `develop`, không bao giờ push thẳng lên `main`.**

---

## 10. Lưu ý đặc biệt cho Windows 11

```powershell
# PowerShell thay cho bash
# Dùng `\` thay cho `/` trong Windows paths (nhưng git dùng `/`)
# Activate Python venv trên Windows:
.\ai-service\venv\Scripts\Activate.ps1
# Nếu lỗi execution policy:
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Docker Desktop phải đang chạy trước khi dùng docker compose
# PostgreSQL connection string dùng localhost (không phải 127.0.0.1)
```
