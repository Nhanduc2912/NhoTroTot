# PROGRESS.md — NhàTrọ Tốt · Theo dõi tiến trình

> **AI Agent:** Cập nhật file này sau MỖI lần commit. Đổi `[ ]` → `[x]`, ghi commit hash và ngày.

**Repo:** https://github.com/Nhanduc2912/NhoTroTot  
**Branch làm việc:** `develop`  
**Cập nhật lần cuối:** _(agent điền)_

---

## 📊 Tổng quan tiến độ

| Phase                             | Tổng task | Hoàn thành | %      |
| --------------------------------- | --------- | ---------- | ------ |
| Phase 0 — Setup & Infrastructure  | 7         | 7          | 100%   |
| Phase 1 — Auth & Core Models      | 5         | 5          | 100%   |
| Phase 2 — Quản lý phòng & khu trọ | 6         | 6          | 100%   |
| Phase 3 — Hợp đồng & Khách thuê   | 4         | 4          | 100%   |
| Phase 4 — Điện nước & Hóa đơn     | 5         | 5          | 100%   |
| Phase 5 — Thanh toán SePay        | 4         | 4          | 100%   |
| Phase 6 — AI OCR                  | 3         | 3          | 100%   |
| Phase 7 — AI Ghép phòng           | 3         | 3          | 100%   |
| Phase 8 — Báo cáo & Dashboard     | 3         | 0          | 0%     |
| Phase 9 — Polish & Deploy         | 4         | 0          | 0%     |
| **TỔNG**                          | **44**    | **37**     | **84%** |

---

## Phase 0 — Setup & Infrastructure

| #   | Task                                                      | Done | Commit | Ngày | Note |
| --- | --------------------------------------------------------- | ---- | ------ | ---- | ---- |
| 0.1 | Khởi tạo repo + branch develop                            | [x]  | 177cfb3 | 11/05 | —    |
| 0.2 | Tạo solution ASP.NET Core 8 (Api + Core + Infrastructure) | [x]  | 177cfb3 | 11/05 | —    |
| 0.3 | Setup EF Core + PostgreSQL + AppDbContext                 | [x]  | 177cfb3 | 11/05 | —    |
| 0.4 | Tạo tất cả Entities + Enums + Migration đầu tiên          | [x]  | 177cfb3 | 11/05 | —    |
| 0.5 | Setup VueJS 3 + Vite + Tailwind v4 + Pinia + Router       | [x]  | 177cfb3 | 11/05 | —    |
| 0.6 | Setup Python FastAPI + venv + requirements.txt            | [x]  | 177cfb3 | 11/05 | —    |
| 0.7 | Docker Compose cho PostgreSQL + pgAdmin                   | [x]  | 177cfb3 | 11/05 | —    |

---

## Phase 1 — Auth & Core Models

| #   | Task                                                 | Done | Commit | Ngày | Note |
| --- | ---------------------------------------------------- | ---- | ------ | ---- | ---- |
| 1.1 | ASP.NET Identity tích hợp, seed role Landlord/Tenant | [x]  | 1a5ed21 | 11/05 | —    |
| 1.2 | API: POST /auth/register, POST /auth/login (JWT)     | [x]  | 1a5ed21 | 11/05 | —    |
| 1.3 | API: POST /auth/refresh, GET /auth/me                | [x]  | 1a5ed21 | 11/05 | —    |
| 1.4 | Frontend: trang Login + Register (2 role)            | [x]  | 1a5ed21 | 11/05 | —    |
| 1.5 | Frontend: Pinia auth store + axios interceptor JWT   | [x]  | 1a5ed21 | 11/05 | —    |

---

## Phase 2 — Quản lý phòng & khu trọ

| #   | Task                                             | Done | Commit | Ngày | Note |
| --- | ------------------------------------------------ | ---- | ------ | ---- | ---- |
| 2.1 | API: CRUD Properties (khu trọ) — Landlord        | [x]  | a22d2cc | 11/05 | —    |
| 2.2 | API: CRUD Rooms + PATCH status — Landlord        | [x]  | a22d2cc | 11/05 | —    |
| 2.3 | API: GET /rooms (public, có filter quận/giá)     | [x]  | a22d2cc | 11/05 | —    |
| 2.4 | Frontend: PropertiesView + RoomsView (Landlord)  | [x]  | a22d2cc | 11/05 | —    |
| 2.5 | Frontend: HomeView tìm phòng + bộ lọc (Tenant)   | [x]  | a22d2cc | 11/05 | —    |
| 2.6 | Frontend: Leaflet map hiển thị phòng trên bản đồ | [x]  | a22d2cc | 11/05 | —    |

---

## Phase 3 — Hợp đồng & Khách thuê

| #   | Task                                                    | Done | Commit | Ngày | Note |
| --- | ------------------------------------------------------- | ---- | ------ | ---- | ---- |
| 3.1 | API: POST /contracts (tạo HĐ) + Migration               | [x]  | 87a1588 | 11/05 | —    |
| 3.2 | API: GET /contracts, PATCH /contracts/{id}/terminate    | [x]  | 87a1588 | 11/05 | —    |
| 3.3 | Frontend: TenantsView — danh sách khách + HĐ (Landlord) | [x]  | 87a1588 | 11/05 | —    |
| 3.4 | Frontend: ContractView — xem HĐ của mình (Tenant)       | [x]  | 87a1588 | 11/05 | —    |

---

## Phase 4 — Điện nước & Hóa đơn

| #   | Task                                                 | Done | Commit | Ngày | Note |
| --- | ---------------------------------------------------- | ---- | ------ | ---- | ---- |
| 4.1 | API: POST /meters (nhập chỉ số thủ công)             | [x]  | 3e46198 | 11/05 | —    |
| 4.2 | Logic tính hóa đơn tự động (InvoiceService)          | [x]  | 3e46198 | 11/05 | —    |
| 4.3 | API: POST /invoices/generate từ meterId              | [x]  | 3e46198 | 11/05 | —    |
| 4.4 | Frontend: MeterView — form nhập chỉ số (Landlord)    | [x]  | 3e46198 | 11/05 | —    |
| 4.5 | Frontend: InvoicesView — danh sách hóa đơn cả 2 role | [x]  | 3e46198 | 11/05 | —    |

---

## Phase 5 — Thanh toán SePay

| #   | Task                                                | Done | Commit | Ngày | Note |
| --- | --------------------------------------------------- | ---- | ------ | ---- | ---- |
| 5.1 | API: POST /payments/create → tạo nội dung CK + QR   | [x]  | 1891eda | 11/05 | —    |
| 5.2 | API: POST /payments/webhook (SePay callback)        | [x]  | 1891eda | 11/05 | —    |
| 5.3 | API: GET /payments/status/{invoiceId} — polling     | [x]  | 1891eda | 11/05 | —    |
| 5.4 | Frontend: PaymentQR.vue + polling xác nhận realtime | [x]  | 1891eda | 11/05 | —    |

---

## Phase 6 — AI OCR đồng hồ điện/nước

| #   | Task                                            | Done | Commit | Ngày | Note |
| --- | ----------------------------------------------- | ---- | ------ | ---- | ---- |
| 6.1 | Python: OCR service (EasyOCR + OpenCV pipeline) | [x]  | 7b242eb | 11/05 | —    |
| 6.2 | FastAPI: POST /ocr/meter endpoint               | [x]  | 7b242eb | 11/05 | —    |
| 6.3 | Backend proxy + Frontend OcrUploader.vue        | [x]  | 7b242eb | 11/05 | —    |

---

## Phase 7 — AI Ghép phòng

| #   | Task                                           | Done | Commit | Ngày | Note |
| --- | ---------------------------------------------- | ---- | ------ | ---- | ---- |
| 7.1 | API: CRUD /roommates/profile (Tenant)          | [x]  | 2f4fba7 | 11/05 | —    |
| 7.2 | Python: Cosine Similarity matching service     | [x]  | 2f4fba7 | 11/05 | —    |
| 7.3 | Frontend: RoommateView — hồ sơ + kết quả gợi ý | [x]  | 2f4fba7 | 11/05 | —    |

---

## Phase 8 — Báo cáo & Dashboard

| #   | Task                                                  | Done | Commit | Ngày | Note |
| --- | ----------------------------------------------------- | ---- | ------ | ---- | ---- |
| 8.1 | API: GET /reports/revenue + /reports/debt             | [x]  | 00770ea | 11/05 | —    |
| 8.2 | Frontend: DashboardView (Landlord) — cards tổng quan  | [x]  | 00770ea | 11/05 | —    |
| 8.3 | Frontend: ReportsView — Chart.js doanh thu theo tháng | [x]  | 00770ea | 11/05 | —    |

---

## Phase 9 — Polish & Deploy

| #   | Task                                  | Done | Commit | Ngày | Note |
| --- | ------------------------------------- | ---- | ------ | ---- | ---- |
| 9.1 | Email thông báo hóa đơn (MailKit)     | [ ]  | —      | —    | —    |
| 9.2 | Maintenance Tickets (báo hỏng)        | [ ]  | —      | —    | —    |
| 9.3 | Deploy Backend lên Railway + env vars | [ ]  | —      | —    | —    |
| 9.4 | Deploy Frontend lên Vercel + env vars | [ ]  | —      | —    | —    |

---

## 🐛 Bugs đang mở

| #   | Mô tả       | Phát hiện | Ưu tiên | Trạng thái |
| --- | ----------- | --------- | ------- | ---------- |
| —   | _(chưa có)_ | —         | —       | —          |

---

## 📝 Quyết định kỹ thuật đã ghi nhận

| Ngày | Quyết định                   | Lý do                             |
| ---- | ---------------------------- | --------------------------------- |
| —    | Dùng Code First EF Core 8    | Không tạo DB thủ công, dễ migrate |
| —    | SePay + ngrok thay vì VNPay  | Không cần đăng ký doanh nghiệp    |
| —    | Polling 3s thay vì WebSocket | Đơn giản hơn, đủ cho demo         |
| —    | VueJS (không Vue + React)    | 1 framework, 5 người dễ phối hợp  |

---

## 🔗 Links quan trọng

- **Repo:** https://github.com/Nhanduc2912/NhoTroTot
- **SePay Dashboard:** https://my.sepay.vn
- **pgAdmin local:** http://localhost:5050
- **API Swagger:** http://localhost:5000/swagger
- **AI Service Docs:** http://localhost:8000/docs
- **Frontend Dev:** http://localhost:5173
