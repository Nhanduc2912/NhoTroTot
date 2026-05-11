# 🏠 NhàTrọ Tốt

> Hệ thống SaaS quản lý nhà trọ toàn diện cho thị trường Việt Nam.  
> Đồ án tốt nghiệp — Nhóm 5 người.

[![Repo](https://img.shields.io/badge/GitHub-NhoTroTot-blue)](https://github.com/Nhanduc2912/NhoTroTot)
[![Progress](https://img.shields.io/badge/Tiến_trình-Xem_PROGRESS.md-green)](./PROGRESS.md)

---

## 🗂️ Tài liệu AI Agent

| File                                                               | Mục đích                       |
| ------------------------------------------------------------------ | ------------------------------ |
| [`GEMINI.md`](./GEMINI.md)                                         | Context chính cho Gemini CLI   |
| [`CLAUDE.md`](./CLAUDE.md)                                         | Context cho Claude Code        |
| [`PROGRESS.md`](./PROGRESS.md)                                     | Theo dõi tiến trình 44 tasks   |
| [`.agent-skills/backend.md`](./.agent-skills/backend.md)           | ASP.NET Core 8 conventions     |
| [`.agent-skills/frontend.md`](./.agent-skills/frontend.md)         | VueJS 3 + Tailwind conventions |
| [`.agent-skills/ai-service.md`](./.agent-skills/ai-service.md)     | Python OCR + Matching          |
| [`.agent-skills/payment.md`](./.agent-skills/payment.md)           | SePay + ngrok workflow         |
| [`.agent-skills/database.md`](./.agent-skills/database.md)         | Code First EF Core 8           |
| [`.agent-skills/git-workflow.md`](./.agent-skills/git-workflow.md) | Auto-commit rules              |

---

## 🚀 Khởi động nhanh (Windows 11)

### Yêu cầu

- Node.js 20+
- .NET 8 SDK
- Python 3.11+
- Docker Desktop
- Git

### Setup lần đầu

```powershell
git clone https://github.com/Nhanduc2912/NhoTroTot.git
cd NhoTroTot
git checkout develop
.\setup.ps1
```

### Chạy development (4 terminal)

```powershell
# Terminal 1 — Database
docker compose up -d postgres

# Terminal 2 — Backend
cd backend
dotnet run --project NhaTroTot.Api

# Terminal 3 — Frontend
cd frontend
npm run dev

# Terminal 4 — AI Service
cd ai-service
.\venv\Scripts\Activate.ps1
uvicorn main:app --reload --port 8000

# Terminal 5 — ngrok (khi test thanh toán)
ngrok http 5000
```

---

## 🛠️ Tech Stack

| Layer      | Công nghệ                                      |
| ---------- | ---------------------------------------------- |
| Frontend   | VueJS 3 + Vite + Tailwind CSS v4 + Pinia       |
| Backend    | ASP.NET Core 8 + EF Core 8 (Code First)        |
| Database   | PostgreSQL 16 (Docker)                         |
| AI Service | Python 3.11 + FastAPI + EasyOCR + scikit-learn |
| Payment    | SePay + ngrok                                  |
| Map        | Leaflet.js + OpenStreetMap                     |

---

## 📊 Tiến trình

Xem [`PROGRESS.md`](./PROGRESS.md) để biết chi tiết 44 tasks theo 10 phases.

---

## 👥 Phân công nhóm (gợi ý)

| Thành viên | Domain                  | Tasks                                    |
| ---------- | ----------------------- | ---------------------------------------- |
| TV1        | Frontend Tenant         | Phase 2.5, 2.6, 7.3                      |
| TV2        | Frontend Landlord       | Phase 2.4, 4.4, 4.5, 8.2, 8.3            |
| TV3        | Backend API             | Phase 1.1–1.3, 2.1–2.3, 3.1–3.2, 4.1–4.3 |
| TV4        | Auth + Payment + Deploy | Phase 1.4–1.5, 5.1–5.4, 9.3–9.4          |
| TV5        | AI Service              | Phase 6.1–6.3, 7.1–7.2                   |

---

## 📱 Screenshots

_(Cập nhật sau khi hoàn thành Phase 2)_
