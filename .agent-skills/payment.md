# .agent-skills/payment.md — SePay + ngrok · Windows 11

## Cài ngrok trên Windows

```powershell
# Option 1: Winget (Windows 11 có sẵn)
winget install ngrok.ngrok

# Option 2: Chocolatey
choco install ngrok

# Option 3: Tải .exe tại https://ngrok.com/download → giải nén vào C:\Tools\

# Đăng ký account miễn phí → lấy authtoken
ngrok authtoken YOUR_TOKEN_HERE

# Chạy tunnel
ngrok http 5000
# → Copy URL dạng: https://abc123.ngrok-free.app
```

## Cấu hình SePay

```
1. Đăng nhập my.sepay.vn
2. Tài khoản ngân hàng → Thêm tài khoản MB Bank (hoặc ngân hàng bạn dùng)
3. Cài đặt Webhook:
   URL: https://abc123.ngrok-free.app/api/payments/webhook
   Secret: (tự đặt → copy vào appsettings.Development.json)
4. Test webhook: SePay có nút "Gửi webhook test"
```

---

## Luồng thanh toán đầy đủ

```
[1] Tenant click "Thanh toán" trên InvoicesView
    ↓
[2] Frontend gọi: POST /api/payments/create { invoiceId: 42 }
    ↓
[3] Backend tạo nội dung: "NHATRO 42"
    Trả về: { accountNumber, bankName, amount, content, qrImageUrl }
    ↓
[4] Frontend hiển thị PaymentQR.vue:
    - QR code ảnh (từ SePay API)
    - Nội dung CK: "NHATRO 42"
    - Số tiền: "1.500.000 ₫"
    - Countdown timer
    - Bắt đầu polling /api/payments/status/42 mỗi 3 giây
    ↓
[5] Tenant mở app ngân hàng → scan QR → chuyển khoản
    ↓
[6] SePay webhook → POST https://ngrok.../api/payments/webhook
    Body: { content: "CHUYEN KHOAN NHATRO 42", transferAmount: 1500000, ... }
    ↓
[7] Backend:
    - Parse invoiceId=42 từ content
    - Tạo Payment record
    - Cập nhật Invoice.Status = Paid
    - Gửi email xác nhận (background)
    - Return 200 OK cho SePay
    ↓
[8] Frontend polling nhận status=Paid
    → Hiển thị "✅ Thanh toán thành công!"
    → Stop polling
```

---

## PaymentService (ASP.NET)

```csharp
// NhaTroTot.Infrastructure\Services\PaymentService.cs
public class PaymentService : IPaymentService
{
    private readonly IConfiguration _config;

    public PaymentService(IConfiguration config) => _config = config;

    public PaymentInitDto CreatePaymentInfo(Invoice invoice)
    {
        var accountNumber = _config["SePay:AccountNumber"]!;
        var bankCode = _config["SePay:BankCode"]!;
        var content = $"NHATRO {invoice.Id}";

        // URL ảnh QR từ SePay (không cần API key)
        var qrUrl = $"https://qr.sepay.vn/img?acc={accountNumber}" +
                    $"&bank={bankCode}" +
                    $"&amount={invoice.TotalAmount}" +
                    $"&des={Uri.EscapeDataString(content)}" +
                    $"&template=compact";

        return new PaymentInitDto(
            AccountNumber: accountNumber,
            BankName: "MB Bank",
            Amount: invoice.TotalAmount,
            Content: content,
            QrImageUrl: qrUrl
        );
    }
}
```

---

## PaymentQR.vue (Frontend)

```vue
<template>
  <div
    class="bg-white rounded-xl border border-gray-200 p-6 text-center space-y-4"
  >
    <!-- QR Code -->
    <img
      :src="payment.qrImageUrl"
      alt="QR thanh toán"
      class="mx-auto w-52 h-52 rounded-lg border"
    />

    <!-- Thông tin CK -->
    <div class="bg-gray-50 rounded-lg p-4 text-left space-y-2 text-sm">
      <div class="flex justify-between">
        <span class="text-gray-500">Ngân hàng</span>
        <span class="font-medium">{{ payment.bankName }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Số tài khoản</span>
        <span class="font-medium font-mono">{{ payment.accountNumber }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Số tiền</span>
        <span class="font-bold text-blue-600">{{
          formatVND(payment.amount)
        }}</span>
      </div>
      <div class="flex justify-between">
        <span class="text-gray-500">Nội dung CK</span>
        <span class="font-medium font-mono text-red-600">{{
          payment.content
        }}</span>
      </div>
    </div>

    <!-- Trạng thái -->
    <div
      v-if="paid"
      class="bg-emerald-50 border border-emerald-200 rounded-lg p-4 text-emerald-700 font-medium"
    >
      ✅ Thanh toán thành công!
    </div>
    <div
      v-else
      class="flex items-center justify-center gap-2 text-gray-500 text-sm"
    >
      <div
        class="animate-spin rounded-full h-4 w-4 border-2 border-blue-500 border-t-transparent"
      ></div>
      Đang chờ xác nhận...
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from "vue";
import { formatVND } from "@/utils/currency";
import * as paymentApi from "@/api/payment.api";

const props = defineProps({
  payment: Object, // { qrImageUrl, bankName, accountNumber, amount, content }
  invoiceId: Number,
});
const emit = defineEmits(["paid"]);

const paid = ref(false);
let interval = null;

onMounted(() => {
  interval = setInterval(async () => {
    try {
      const res = await paymentApi.checkStatus(props.invoiceId);
      if (res.status === "Paid") {
        paid.value = true;
        clearInterval(interval);
        emit("paid");
      }
    } catch {
      /* bỏ qua lỗi mạng tạm thời */
    }
  }, 3000);
});

onUnmounted(() => clearInterval(interval));
</script>
```

---

## Test webhook không cần chuyển tiền thật

```powershell
# PowerShell — giả lập SePay gọi webhook vào localhost
$body = @{
    id = 1
    gateway = "MB"
    transactionDate = "2024-01-15 10:30:00"
    accountNumber = "XXXXXXXXXX"
    code = "TXN001"
    content = "CHUYEN KHOAN NHATRO 1 THANH TOAN TIEN PHONG"
    transferAmount = 1500000
    accumulated = 1500000
    referenceCode = "FT24015XXXXXX"
    description = ""
    transferType = "in"
    subAccount = $null
} | ConvertTo-Json

Invoke-RestMethod `
    -Uri "http://localhost:5000/api/payments/webhook" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body
```

---

## SePayWebhookDto (C#)

```csharp
public record SePayWebhookDto(
    int Id,
    string Gateway,
    string TransactionDate,
    string AccountNumber,
    string? Code,
    string? Content,          // ← parse NHATRO {invoiceId} từ đây
    decimal TransferAmount,
    decimal Accumulated,
    string? ReferenceCode,
    string? Description,
    string TransferType,      // "in" = tiền vào, "out" = tiền ra
    string? SubAccount
);

public record PaymentInitDto(
    string AccountNumber,
    string BankName,
    decimal Amount,
    string Content,
    string QrImageUrl
);
```
